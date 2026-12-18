using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SL.MLineDataPrecisionTracking.Core.Services;
using SL.MLineDataPrecisionTracking.Core.Services.DataCollection;
using SL.MLineDataPrecisionTracking.Infrastructure.Storage;
using SL.MLineDataPrecisionTracking.Models.Domain;
using SL.MLineDataPrecisionTracking.Models.Entities;

namespace SL.MLineDataPrecisionTracking.Service.Controllers
{
    public class DeviceCollectionConfigController : ApiController
    {
        PlcAddressExcelImportService _plcImport;
        Tb_DataCollectionPathConfigRepository _pathConfigRepository;
        DataCollectionPathConfigCache _pathConfigCache;

        public DeviceCollectionConfigController(
            PlcAddressExcelImportService plcImport,
            Tb_DataCollectionPathConfigRepository pathConfigRepository,
            DataCollectionPathConfigCache pathConfigCache
        )
        {
            _plcImport = plcImport;
            _pathConfigRepository = pathConfigRepository;
            _pathConfigCache = pathConfigCache;
        }

        /// <summary>
        /// 获取数据采集路径配置（优先内存缓存，未初始化则读库）
        /// </summary>
        /// <param name="serviceId">服务ID</param>
        /// <returns>路径配置</returns>
        [HttpPost]
        public async Task<ApiResult<Tb_DataCollectionPathConfig>> GetPathConfig(
            [FromBody] string serviceId
        )
        {
            if (string.IsNullOrWhiteSpace(serviceId))
            {
                return ApiResult<Tb_DataCollectionPathConfig>.Fail("serviceId不能为空");
            }

            // 内存优先：服务已启动时直接返回缓存
            var cached = _pathConfigCache.Get(serviceId);
            if (!string.IsNullOrWhiteSpace(cached))
            {
                return ApiResult<Tb_DataCollectionPathConfig>.Success(
                    new Tb_DataCollectionPathConfig
                    {
                        ServiceId = serviceId,
                        BasePath = cached,
                        Remark = "来自内存缓存",
                    }
                );
            }

            var config = await _pathConfigRepository.GetByServiceIdAsync(serviceId);
            if (config == null)
            {
                return ApiResult<Tb_DataCollectionPathConfig>.Success(
                    new Tb_DataCollectionPathConfig { ServiceId = serviceId, BasePath = string.Empty },
                    "尚未配置"
                );
            }
            return ApiResult<Tb_DataCollectionPathConfig>.Success(config);
        }

        /// <summary>
        /// 保存数据采集路径配置：写数据库并同步更新内存缓存
        /// </summary>
        /// <param name="config">路径配置</param>
        /// <returns>操作结果</returns>
        [HttpPost]
        public async Task<ApiResult> SavePathConfig([FromBody] Tb_DataCollectionPathConfig config)
        {
            if (config == null || string.IsNullOrWhiteSpace(config.ServiceId))
            {
                return ApiResult.Fail("配置信息不完整");
            }
            if (string.IsNullOrWhiteSpace(config.BasePath))
            {
                return ApiResult.Fail("数据根目录不能为空");
            }

            if (string.IsNullOrWhiteSpace(config.LastOperator))
            {
                config.LastOperator = "Client";
            }

            var ok = await _pathConfigRepository.SaveAsync(config);
            if (!ok)
            {
                return ApiResult.Fail("保存失败");
            }

            // 数据库写入成功后，同步修改内存
            _pathConfigCache.Set(config.ServiceId, config.BasePath.Trim());
            return ApiResult.Success("保存成功，内存缓存已同步更新");
        }

        /// <summary>
        /// 导入PLC点位信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiResult> ImportPlcPoints()
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                {
                    return ApiResult.Fail("请求内容不是multipart/form-data格式");
                }

                var provider = new MultipartMemoryStreamProvider();
                await Request.Content.ReadAsMultipartAsync(provider);

                foreach (var content in provider.Contents)
                {
                    var fileName = content.Headers.ContentDisposition.FileName.Trim('\"');
                    
                    if (!IsValidExcelFile(fileName))
                    {
                        return ApiResult.Fail("无效的文件格式，只支持.xlsx文件");
                    }

                    using (var stream = await content.ReadAsStreamAsync())
                    {
                        var result = await _plcImport.ImportPlcPointsAsync(stream);
                        if (result)
                        {
                            return ApiResult.Success("导入成功");
                        }
                        else
                        {
                            return ApiResult.Fail("导入失败");
                        }
                    }
                }

                return ApiResult.Fail("未找到上传的文件");
            }
            catch (Exception ex)
            {
                return ApiResult.Fail($"导入失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 验证Excel文件
        /// </summary>
        private bool IsValidExcelFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            var extension = Path.GetExtension(fileName)?.ToLower();
            return extension == ".xlsx";
        }
    }
}