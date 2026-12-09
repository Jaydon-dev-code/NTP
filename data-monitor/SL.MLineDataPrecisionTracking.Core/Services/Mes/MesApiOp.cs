using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.HSSF.Record.Chart;
using SL.MLineDataPrecisionTracking.Infrastructure.Common;
using SL.MLineDataPrecisionTracking.Infrastructure.Http;
using SL.MLineDataPrecisionTracking.Models.Domain;
using SL.MLineDataPrecisionTracking.Models.Dtos.Mes;

namespace SL.MLineDataPrecisionTracking.Core.Services.Mes
{
    public class MesApiOp : BaseHttp
    {
        protected override string _controllerName => "";

        protected override Uri InitHttpUri() =>
            new Uri($"{ConfigurationManager.AppSettings["MesPushUri"]}/");

        public async Task<bool> DataAcquisition(
            List<MesDataAcquisitionUploadItemDTO> mesDataAcquisitionUploads
        )
        {
            var batchSize = 100;
            for (int i = 0; i < mesDataAcquisitionUploads.Count; i += batchSize)
            {
                var batch = mesDataAcquisitionUploads.Skip(i).Take(batchSize).ToList();
                var re = await PostOtherAsync<MesResponse>(
                    "tracing/data_acquisition/upload",
                    batch
                );
                if (re.IsSuccess is false)
                {
                    return re.IsSuccess;
                }
            }

            return true;
        }

        public async Task<bool> ProcessCompletion(string orderNo, int okQty, string dataSoure)
        {
            var data = new
            {
                factoryCode = MesHelper.Factory6Code,
                workOrderNo = orderNo,
                palletNo = "",
                goodQty = okQty,
                badQty = 0,
                badReason = "",
                equipCode = "",
                agvCode = "",
                createBy = dataSoure,
            };
            Serilog.Log.Information(
                "[MES：OK数量推送]【{dataSoure}】推送数据为{data}",
                dataSoure,
                data
            );
            var re = await PostOtherAsync<MesResponse>("process/completion", data);
            var reMsg = re.IsSuccess ? re.Data.Message : "推送失败";
            Serilog.Log.Information(
                "[MES：OK数量推送]【{dataSoure}】推送结果为{reMsg}",
                dataSoure,
                reMsg
            );
            return re.IsSuccess ? re.Data.Code == 200 : re.IsSuccess;
        }
    }
}
