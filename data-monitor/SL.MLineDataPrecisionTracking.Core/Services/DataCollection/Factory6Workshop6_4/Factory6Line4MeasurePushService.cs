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
using SL.MLineDataPrecisionTracking.Models.Enum;

namespace SL.MLineDataPrecisionTracking.Core.Services.DataCollection.Factory6Workshop6_4
{
    public class Factory6Line4MeasurePushService : Factory6Line2MeasurePushService
    {
        protected override string _serviceName => "6分厂4号线测量数据推送";
        protected override string _lineNumber => "6-4";
        const string AbsMeasureRecord = "ABS测量记录";
        const string FlangeSortMeasureRecord = "法兰盘分选测量记录";
        const string AssemblyMeasureRecord = "合套测量记录";
        const string InnerRingHeightMeasureRecord = "内圈高度测量记录";
        const string TorqueMeasureRecord = "扭矩测量记录";
        const string RunoutMeasureRecord = "跳动测量记录";
        const string OuterRingMeasureRecord = "外圈测量测量记录";
        const string PressFitMeasureRecord = "压装测量记录";

        public Factory6Line4MeasurePushService(
            ThirdPartyDb thirdPartyDb,
            Tb_MesMeasureSourceRepository sourceRepository,
            Tb_MesPushCursorRepository cursorRepository,
            MesApiOp mesApiOp,
            MesOrderOP mesOrderOP
        )
            : base(thirdPartyDb, sourceRepository, cursorRepository, mesApiOp, mesOrderOP) { }

        protected override  async Task PuseOkNumberToMes(
            TableQuery cfg,
            Result<List<MesDataAcquisitionUploadItemDTO>> result
        )
        {
            if (cfg.TableName == TorqueMeasureRecord)
            {
                int insterNumber = result.Data.Count(x => x.TestResult == ResultEnum.OK.ToString());
                if (insterNumber > 0)
                {
                    await _mesApiOp.ProcessCompletion(_mesOrderOP.OrderNo, insterNumber, "64");
                }
            }
        }

        protected override void InitQueryConfigs()
        {
            QueryConfigs = new[]
            {
                // ABS 测量记录（测量时间列可空，WHERE 条件自动排除 NULL 行）
                new TableQuery
                {
                    TableName = AbsMeasureRecord,
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP140",
                            EquipCode = "ZP37-14",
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
                    TableName = FlangeSortMeasureRecord,
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP30",
                            EquipCode = "ZP37-03",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "内法兰盘测量") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = AssemblyMeasureRecord,
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP70",
                            EquipCode = "ZP37-07",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("外圈测量值", "外法兰盘测量") },
                        },
                        new ColumnGroup
                        {
                            RouteCode = "OP70",
                            EquipCode = "ZP37-07",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("内圈测量值", "内圈测量") },
                        },
                        new ColumnGroup
                        {
                            RouteCode = "OP70",
                            EquipCode = "ZP37-07",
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
                    TableName = TorqueMeasureRecord,
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP160",
                            EquipCode = "ZP37-17",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "扭矩测量值") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = InnerRingHeightMeasureRecord,
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP90",
                            EquipCode = "ZP37-09",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "内圈高度测量值") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = RunoutMeasureRecord,
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP160",
                            EquipCode = "ZP37-17",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "跳动测量值") },
                        },
                        new ColumnGroup
                        {
                            RouteCode = "OP160",
                            EquipCode = "ZP37-17",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("压装深度", "压装测量值") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = OuterRingMeasureRecord,
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP60",
                            EquipCode = "ZP37-06",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "外圈测量值") },
                        },
                    },
                },
                new TableQuery
                {
                    TableName = PressFitMeasureRecord,
                    Groups = new[]
                    {
                        new ColumnGroup
                        {
                            RouteCode = "OP70",
                            EquipCode = "ZP37-07",
                            ResultColumn = "测量结果",
                            ValueColumns = new[] { new ValueColumn("测量值", "压装测量值") },
                        },
                    },
                },
            };
        }
    }
}
