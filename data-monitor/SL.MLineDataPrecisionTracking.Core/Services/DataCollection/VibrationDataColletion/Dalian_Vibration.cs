using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Hubs;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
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
    /// 大连振动数据采集：读取客户端配置目录下当日 Excel 最后一个非空行的第6、7列
    /// 目录结构：{BasePath}\{yyyy-MM}\{M-d}.xlsx（文件可能被其他软件持续写入）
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
            return Result.Success();
            if (_vibReTmp != _vibRe)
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
            // 运行期只读内存缓存
            var basePath = _pathConfigCache.Get(ServiceId);
            if (string.IsNullOrWhiteSpace(basePath))
            {
                return Result<object>.Fail("路径未初始化，请先在客户端配置并启动服务");
            }

            var filePath = BuildTodayFilePath(basePath);
            if (!File.Exists(filePath))
            {
                return Result<object>.Fail($"今日数据文件不存在: {filePath}");
            }

            try
            {
                using (
                    var fs = new FileStream(
                        filePath,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite | FileShare.Delete
                    )
                )
                using (var sr = new StreamReader(fs, Encoding.GetEncoding("GBK")))
                {
                    List<string> lines = new List<string>();
                    string line;
                    while ((line = await sr.ReadLineAsync()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                            lines.Add(line);
                    }

                    if (lines.Count <= 1)
                    {
                        return Result<object>.Fail("文件无有效数据行");
                    }

                    // 表头是第0行，最后一条数据是 lines.Last()
                    string lastLine = lines.Last();
                    // tab分割
                    string[] cols = lastLine.Split('\t');

                    // 第6、7列（业务：有效值、峰值，1-based：6、7 → 数组索引 5、6）
                    if (cols.Length < 7)
                    {
                        return Result<object>.Fail("该行字段数量不足，缺少有效值或峰值");
                    }
                    string col6 = cols[5].Trim();
                    string col7 = cols[6].Trim();

                    if (string.IsNullOrEmpty(col6) || string.IsNullOrEmpty(col7))
                    {
                        return Result<object>.Fail("Excel文件有效值或峰值无效。");
                    }

                    return Result<object>.Success(
                        new DalianVibrationReading
                        {
                            FilePath = filePath,
                            RowIndex = lines.Count, // 表头+数据行，和原来RowNum含义对齐
                            Col6 = col6,
                            Col7 = col7,
                            ReadTime = DateTime.Now,
                        }
                    );
                }
            }
            catch (IOException ex)
            {
                return Result<object>.Fail($"读取文件失败(文件被占用): {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result<object>.Fail($"读取文件异常: {ex.Message}");
            }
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
                    "[大连振动]读取成功 文件:{FilePath} 行:{RowIndex} 第6列:{Col6} 第7列:{Col7}",
                    reading.FilePath,
                    reading.RowIndex,
                    reading.Col6,
                    reading.Col7
                );
                _vibrationRMS.Value = new List<object>() { double.Parse(reading.Col6) };
                _vibrationPeak.Value = new List<object>() { double.Parse(reading.Col7) };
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
            return Task.CompletedTask;
        }

        /// <summary>
        /// 按 {BasePath}\{yyyy-MM}\{M-d}.xlsx 组织当日文件路径
        /// </summary>
        public string BuildTodayFilePath(string basePath, DateTime? now = null)
        {
            var time = now ?? DateTime.Now;
            var monthFolder = time.ToString("yyyy-MM");
            var fileName = time.ToString("M-d") + ".xls";
            return Path.Combine(basePath, monthFolder, fileName);
        }

        /// <summary>
        /// 自底向上找最后一个非空白行
        /// </summary>
        private IRow FindLastNonBlankRow(ISheet sheet)
        {
            for (int i = sheet.LastRowNum; i >= 0; i--)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                {
                    continue;
                }

                for (int c = 0; c < row.LastCellNum; c++)
                {
                    ICell cell = row.GetCell(c);
                    if (cell != null && !string.IsNullOrWhiteSpace(GetCellText(row, c)))
                    {
                        return row;
                    }
                }
            }
            return null;
        }

        private string GetCellText(IRow row, int columnIndex)
        {
            ICell cell = row.GetCell(columnIndex);
            if (cell == null)
            {
                return string.Empty;
            }

            try
            {
                if (cell.CellType == CellType.Formula)
                {
                    var evaluator = cell
                        .Sheet?.Workbook?.GetCreationHelper()
                        ?.CreateFormulaEvaluator();
                    if (evaluator != null)
                    {
                        return evaluator.Evaluate(cell)?.StringValue ?? string.Empty;
                    }
                }
                return cell.ToString()?.Trim() ?? string.Empty;
            }
            catch
            {
                return cell.ToString()?.Trim() ?? string.Empty;
            }
        }
    }

    /// <summary>
    /// 大连振动单次读取结果
    /// </summary>
    public class DalianVibrationReading
    {
        /// <summary>本次读取的文件完整路径</summary>
        public string FilePath { get; set; }

        /// <summary>最后一个非空行号（1-based）</summary>
        public int RowIndex { get; set; }

        /// <summary>第6列内容</summary>
        public string Col6 { get; set; }

        /// <summary>第7列内容</summary>
        public string Col7 { get; set; }

        /// <summary>读取时间</summary>
        public DateTime ReadTime { get; set; }
    }
}
