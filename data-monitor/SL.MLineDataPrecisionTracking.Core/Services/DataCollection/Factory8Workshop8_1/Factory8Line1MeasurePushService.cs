using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SL.MLineDataPrecisionTracking.Core.Services.DataCollection.Factory6Line2;
using SL.MLineDataPrecisionTracking.Core.Services.Mes;
using SL.MLineDataPrecisionTracking.Infrastructure.Storage;
using SL.MLineDataPrecisionTracking.Models.Domain;
using SL.MLineDataPrecisionTracking.Models.Dtos.Mes;

namespace SL.MLineDataPrecisionTracking.Core.Services.DataCollection.Factory8Workshop8_1
{
    public class Factory8Line1MeasurePushService : Factory6Line2MeasurePushService
    {
        protected override string _serviceName => "8分厂1号线测量数据推送";
        protected override string _lineNumber => "8-1";

        public Factory8Line1MeasurePushService(
            ThirdPartyDb thirdPartyDb,
            Tb_MesMeasureSourceRepository sourceRepository,
            Tb_MesPushCursorRepository cursorRepository,
            MesApiOp mesApiOp,
            MesOrderOP mesOrderOP
        )
            : base(thirdPartyDb, sourceRepository, cursorRepository, mesApiOp, mesOrderOP) { }

        protected override Task PuseOkNumberToMes(
            TableQuery cfg,
            Result<List<MesDataAcquisitionUploadItemDTO>> result
        )
        {
            return Task.CompletedTask;
        }

        protected override void InitQueryConfigs()
        {
            QueryConfigs = new[]
            {
                // ABS 测量记录（测量时间列可空，WHERE 条件自动排除 NULL 行）
                new TableQuery
                {
                    TableName = "ABS测量记录",
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP140",
                            EquipCode = "ZP38-14",
                            ResultColumn = "测量结果",
                            ValueColumns = new[]
                            {
                                new ValueColumn("齿数", "ABS齿数"),
                                new ValueColumn("工作气隙", "ABS工作气隙"),
                                new ValueColumn("Rising_TPD", "ABS_Rising_TPD"),
                                new ValueColumn("Failing_TPD", "ABS_Failing_TPD"),
                            },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = "法兰盘分选测量记录",
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP30",
                            EquipCode = "ZP38-03",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "法兰盘分选测量") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = "合套测量记录",
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP90",
                            EquipCode = "ZP38-09",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("内圈测量值", "内圈测量值") },
                        },
                        new ColumnGroup
                        {
                            RouteCode = "OP60",
                            EquipCode = "ZP38-06",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("外圈测量值", "外圈测量值") },
                        },
                        new ColumnGroup
                        {
                            RouteCode = "OP03",
                            EquipCode = "ZP38-03",
                            ResultColumn = "测量结果",
                            ValueColumns = new[]
                            {
                                new ValueColumn("法兰盘测量值", "法兰盘测量值"),
                            },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = "扭矩测量记录",
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP180",
                            EquipCode = "ZP38-16",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "扭矩值") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = "跳动测量记录",
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP170",
                            EquipCode = "ZP38-15",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "跳动值") },
                        },
                        new ColumnGroup
                        {
                            RouteCode = "OP170",
                            EquipCode = "ZP38-15",
                            ResultColumn = "辅助_深度结果",
                            ValueColumns = new[] { new ValueColumn("压装深度", "压装深度值") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = "外圈测量测量记录",
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP60",
                            EquipCode = "ZP38-06",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "外圈测量值") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = "压装测量记录",
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP140",
                            EquipCode = "ZP38-14",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "压装测量值") },
                        },
                    },
                },
            };
        }
    }
}
