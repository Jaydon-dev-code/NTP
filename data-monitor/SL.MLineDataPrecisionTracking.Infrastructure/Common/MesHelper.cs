using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using NPOI.SS.Formula.Functions;

namespace SL.MLineDataPrecisionTracking.Infrastructure.Common
{
    public class MesHelper
    {
        /// <summary>
        /// 租户id字段，6分厂的都传固定值：2089887246511734786
        /// </summary>
        public const long Factory6TenantId = 2089887246511734786;

        public const string Factory6Code = "2301-010";
    }
}
