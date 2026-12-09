using SL.MLineDataPrecisionTracking.Core.Services.DataCollection.Factory6Line2;
using SL.MLineDataPrecisionTracking.Core.Services.Mes;
using SL.MLineDataPrecisionTracking.Infrastructure.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SL.MLineDataPrecisionTracking.Core.Services.DataCollection.Factory8Workshop8_1
{
    public class Factory8Line1MeasurePushService : Factory6Line2MeasurePushService
    {
        protected override string _serviceName => "8分厂1号线测量数据推送";
        protected override string _lineNumber => "8-1";
        public Factory8Line1MeasurePushService(ThirdPartyDb thirdPartyDb, Tb_MesMeasureSourceRepository sourceRepository, Tb_MesPushCursorRepository cursorRepository, MesApiOp mesApiOp, MesOrderOP mesOrderOP) : base(thirdPartyDb, sourceRepository, cursorRepository, mesApiOp, mesOrderOP)
        {
        }
    }
}
