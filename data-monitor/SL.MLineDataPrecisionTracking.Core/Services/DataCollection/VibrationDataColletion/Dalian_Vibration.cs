using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Hubs;
using SL.MLineDataPrecisionTracking.Core.Hubs;
using SL.MLineDataPrecisionTracking.Infrastructure.Expand;
using SL.MLineDataPrecisionTracking.Infrastructure.PLCCommunication;
using SL.MLineDataPrecisionTracking.Infrastructure.Storage;
using SL.MLineDataPrecisionTracking.Models.Domain;
using SL.MLineDataPrecisionTracking.Models.Dtos;
using SqlSugar;
using SqlSugar.Extensions;

namespace SL.MLineDataPrecisionTracking.Core.Services.DataCollection.VibrationDataColletion
{
    /// <summary>
    /// 大连振动数据采集：直读 accd（Access）数据库 DATA 表最后一条数据的有效值、峰值
    /// 「振动采集路径」配置存放 accd 数据库路径，连接串由固定字符串与该路径拼接
    /// 路径缓存：启动时从数据库加载一次，客户端保存时同步更新内存，运行期只读内存。
    /// </summary>
    public class Dalian_Vibration : DataCollectionServiceAbstract
    {
        /// <summary>
        /// 与 DataCollectionServiceManager 中 ServiceId（类名）保持一致
        /// </summary>
        public const string ServiceId = nameof(Dalian_Vibration);

        protected override string _serviceName => "大连振动";

        protected Tb_EquipmentRepository _equipmentRepository;
        private readonly Tb_DataCollectionPathConfigRepository _pathConfigRepository;
        private readonly DataCollectionPathConfigCache _pathConfigCache;
        McpCommunication _mcpCommunication;
        DevPlcPointDto _vibOK;
        DevPlcPointDto _vibNG;

        /// <summary>
        /// 振动有效值
        /// </summary>
        DevPlcPointDto _vibrationRMS;

        /// <summary>
        /// 振动峰值
        /// </summary>
        DevPlcPointDto _vibrationPeak;
        DevPlcPointDto _vibrationHeartbeat;
        List<DevPlcPointDto> _vibResultPlcInfo;
        byte _vibReTmp;
        byte _vibRe;

        short _heartbeatValue;

        public Dalian_Vibration(
            Tb_DataCollectionPathConfigRepository pathConfigRepository,
            DataCollectionPathConfigCache pathConfigCache,
            Tb_EquipmentRepository equipmentRepository,
            McpCommunication mcpCommunication
        )
        {
            _equipmentRepository = equipmentRepository;
            _pathConfigRepository = pathConfigRepository;
            _pathConfigCache = pathConfigCache;
            _mcpCommunication = mcpCommunication;
        }

        /// <summary>
        /// 服务启动时从数据库加载路径到内存，之后运行期不再查库
        /// </summary>
        protected override async Task<Result> InitAsync()
        {
            var readPlcPoint = await ReadPlcPoint();
            if (readPlcPoint.IsSuccess == false)
            {
                return readPlcPoint;
            }
            _vibOK = readPlcPoint.Data.First(x => x.PointName == "振动OK");
            _vibNG = readPlcPoint.Data.First(x => x.PointName == "振动NG");
            _vibrationRMS = readPlcPoint.Data.First(x => x.PointName == "振动有效值");
            _vibrationPeak = readPlcPoint.Data.First(x => x.PointName == "振动峰值");
            _vibrationHeartbeat = readPlcPoint.Data.First(x => x.PointName == "Plc心跳");
            _vibResultPlcInfo = new List<DevPlcPointDto>() { _vibOK, _vibNG };
            var config = await _pathConfigRepository.GetByServiceIdAsync(ServiceId);
            if (config == null || string.IsNullOrWhiteSpace(config.BasePath))
            {
                Serilog.Log.Warning(
                    "[大连振动]数据库中未配置数据根目录，请在客户端「振动采集路径」中设置后重启服务"
                );
                _pathConfigCache.Remove(ServiceId);
            }
            else
            {
                _pathConfigCache.Set(ServiceId, config.BasePath);
                Serilog.Log.Information(
                    "[大连振动]已从数据库加载数据根目录: {BasePath}",
                    config.BasePath
                );
            }
            return Result.Success();
        }

        protected override async Task<Result> HandshakeAsync()
        {
            var re = _mcpCommunication.Read(_vibResultPlcInfo);
            if (re.IsSuccess == false)
            {
                return Result.Fail("PLC通讯失败");
            }
            _vibReTmp = DataConvertExpand.BoolArrayToByte(
                new bool[] { _vibOK.Value[0].ObjToBool(), _vibNG.Value[0].ObjToBool() }
            );
            if (_vibReTmp != _vibRe && _vibReTmp != 0)
            {
                return Result.Success();
            }
            else
            {
                return Result.Fail("PLC未触发采集信号");
            }
        }

        protected override async Task<Result<object>> InteractAsync()
        {
            // 运行期只读内存缓存：此处存放 accd（Access）数据库路径
            var dataPath = _pathConfigCache.Get(ServiceId);
            if (string.IsNullOrWhiteSpace(dataPath))
            {
                return Result<object>.Fail("路径未初始化，请先在客户端配置并启动服务");
            }

            var connectionString = BuildAccdConnectionString(dataPath);
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return Result<object>.Fail(
                    "accd数据库连接串未配置(BuildAccdConnectionString待实现)"
                );
            }

            try
            {
                var reading = await ReadAccdLastVibrationAsync(connectionString, dataPath);
                return Result<object>.Success(reading);
            }
            catch (Exception ex)
            {
                return Result<object>.Fail($"读取accd数据库异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 拼接 accd（Access）数据库连接串：固定字符串 + _pathConfigCache 中的路径
        /// </summary>
        private string BuildAccdConnectionString(string dataPath)
        {
            // TODO: 固定字符串 + dataPath 拼接，待补充实现
            return $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dataPath}";
        }

        /// <summary>
        /// 读取 DATA 表最后一条数据的有效值、峰值
        /// </summary>
        private async Task<DalianVibrationReading> ReadAccdLastVibrationAsync(
            string connectionString,
            string dataPath
        )
        {
            var db = new SqlSugarScope(
                new ConnectionConfig
                {
                    ConnectionString = connectionString,
                    DbType = DbType.Access,
                    IsAutoCloseConnection = true,
                }
            );

            var rows = await db.Ado.SqlQueryAsync<DalianVibrationReading>(
                "SELECT TOP 1 [有效值] AS Rms, [峰值] AS Peak FROM [DATA] ORDER BY [ID] DESC"
            );
            var row = rows?.FirstOrDefault();
            if (row == null)
            {
                throw new InvalidOperationException("DATA表无数据");
            }
            if (string.IsNullOrWhiteSpace(row.Rms) || string.IsNullOrWhiteSpace(row.Peak))
            {
                throw new InvalidOperationException("DATA表有效值或峰值无效");
            }

            row.FilePath = dataPath;
            row.ReadTime = DateTime.Now;
            return row;
        }

        private async Task<Result<List<DevPlcPointDto>>> ReadPlcPoint()
        {
            var linePoint = await _equipmentRepository.GetEquipmentAllAsync(x =>
                x.DeviceName == _serviceName
            );
            if (linePoint is null)
            {
                return Result<List<DevPlcPointDto>>.Fail("未找到设备点位信息");
            }

            var linePlcInfo = new List<DevPlcPointDto>();
            foreach (var plcLinkeInfo in linePoint.PlcConnections)
            {
                foreach (var plcAddres in plcLinkeInfo.Points)
                {
                    linePlcInfo.Add(
                        new DevPlcPointDto(
                            linePoint.DeviceName,
                            plcAddres.PointName,
                            plcLinkeInfo.IpAddress,
                            plcLinkeInfo.Port,
                            plcAddres.Area,
                            plcAddres.DataType.ToTypeCode(),
                            plcAddres.Address,
                            plcAddres.Length,
                            plcAddres.ReadFormula,
                            plcAddres.WriteFormula
                        )
                    );
                }
            }

            if (linePlcInfo == null || linePlcInfo.Count <= 0)
            {
                return Result<List<DevPlcPointDto>>.Fail("点位数据异常");
            }

            return Result<List<DevPlcPointDto>>.Success(linePlcInfo);
        }

        protected override Task NotifyAsync(Result<object> interact)
        {
            if (interact?.Data is DalianVibrationReading reading)
            {
                Serilog.Log.Information(
                    "[大连振动]读取成功 数据库:{DataPath} 有效值:{Rms} 峰值:{Peak}",
                    reading.FilePath,
                    reading.Rms,
                    reading.Peak
                );
                _vibrationRMS.Value = new List<object>() { double.Parse(reading.Rms) };
                _vibrationPeak.Value = new List<object>() { double.Parse(reading.Peak) };
                _mcpCommunication.Write(_vibrationRMS);
                _mcpCommunication.Write(_vibrationPeak);
            }
            if (_heartbeatValue >= short.MaxValue)
            {
                _heartbeatValue = 0;
            }
            else
            {
                _heartbeatValue++;
            }
            _vibrationHeartbeat.Value = new List<object>() { _heartbeatValue };
            _mcpCommunication.Write(_vibrationHeartbeat);
            _vibRe = _vibReTmp;
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// 大连振动单次读取结果
    /// </summary>
    public class DalianVibrationReading
    {
        /// <summary>本次读取的 accd 数据库路径</summary>
        public string FilePath { get; set; }

        /// <summary>有效值</summary>
        public string Rms { get; set; }

        /// <summary>峰值</summary>
        public string Peak { get; set; }

        /// <summary>读取时间</summary>
        public DateTime ReadTime { get; set; }
    }
}
