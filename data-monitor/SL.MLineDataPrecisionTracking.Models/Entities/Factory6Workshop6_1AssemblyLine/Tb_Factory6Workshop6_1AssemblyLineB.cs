using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace SL.MLineDataPrecisionTracking.Models.Entities.Factory6Workshop6_1AssemblyLine
{
    [SugarTable("Factory6Workshop6_1AssemblyLineB")]
    public class Tb_Factory6Workshop6_1AssemblyLineB
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>
        /// ColumnDescription = "a线主键ID"
        /// </summary>
        [SugarColumn(DefaultValue = "0")]
        public int ALineFID { get; set; }

        /// <summary>
        /// A线采集时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? ALineRecordTime { get; set; }

        /// <summary>
        /// 二维码打标内容
        /// </summary>
        [SugarColumn(ColumnDescription = "序列码")]
        public string MarkingNo { get; set; }

        /// <summary>
        /// 托盘号
        /// </summary>
        [SugarColumn(ColumnDescription = "托盘号B")]
        public string TrayNoB { get; set; }

        /// <summary>
        /// 型号
        /// </summary>
        [SugarColumn(ColumnDescription = "型号B")]
        public string ModelNoB { get; set; }

        /// <summary>
        /// 屏蔽工位
        /// </summary>
        [SugarColumn(ColumnDescription = "屏蔽工位B", ColumnDataType = "varchar(500)")]
        public string ShieldStationB { get; set; }

        /// <summary>
        /// NG代码
        /// </summary>
        [SugarColumn(ColumnDescription = "NG代码B")]
        public string NgCodeB { get; set; }

        /// <summary>
        /// A线托盘编号
        /// </summary>
        [SugarColumn(ColumnDescription = "A线托盘编号")]
        public string LineATrayNo { get; set; }

        /// <summary>
        /// 识别代码
        /// </summary>
        [SugarColumn(ColumnDescription = "识别代码")]
        public string IdentificationCode { get; set; }

        /// <summary>
        /// 正游隙检测值
        /// </summary>
        [SugarColumn(ColumnDescription = "正游隙检测值")]
        public string PositiveClearanceValue { get; set; }

        /// <summary>
        /// 游隙压力值
        /// </summary>
        [SugarColumn(ColumnDescription = "游隙压力值", DefaultValue = " ")]
        public string ClearancePressureValue { get; set; }

        /// <summary>
        /// 位移量
        /// </summary>
        [SugarColumn(ColumnDescription = "位移量")]
        public string DisplacementValue { get; set; }

        /// <summary>
        /// 负游隙检测值
        /// </summary>
        [SugarColumn(ColumnDescription = "负游隙检测值")]
        public string NegativeClearanceValue { get; set; }

        /// <summary>
        /// 密封圈压装压力
        /// </summary>
        [SugarColumn(ColumnDescription = "密封圈压装压力")]
        public string SealRingPressPressure { get; set; }

        /// <summary>
        /// 密封圈压装位移
        /// </summary>
        [SugarColumn(ColumnDescription = "密封圈压装位移B")]
        public string SealRingPressDisplacementB { get; set; }

        /// <summary>
        /// 磁性圈平行差检测传感器1
        /// </summary>
        [SugarColumn(ColumnDescription = "磁性圈平行差检测传感器1")]
        public string MagneticRingParallelSensor1 { get; set; }

        /// <summary>
        /// 磁性圈平行差检测传感器2
        /// </summary>
        [SugarColumn(ColumnDescription = "磁性圈平行差检测传感器2")]
        public string MagneticRingParallelSensor2 { get; set; }

        /// <summary>
        /// 磁性圈平行差检测传感器3
        /// </summary>
        [SugarColumn(ColumnDescription = "磁性圈平行差检测传感器3")]
        public string MagneticRingParallelSensor3 { get; set; }

        /// <summary>
        /// 磁性圈平行差平均值
        /// </summary>
        [SugarColumn(ColumnDescription = "磁性圈平行差平均值", DefaultValue = " ")]
        public string MagneticRingParallelAVG { get; set; }

        /// <summary>
        /// 端跳值轴
        /// </summary>
        [SugarColumn(ColumnDescription = "端跳值轴")]
        public string EndRunoutAxis { get; set; }

        /// <summary>
        /// 端跳值平面
        /// </summary>
        [SugarColumn(ColumnDescription = "端跳值平面")]
        public string EndRunoutPlane { get; set; }

        /// <summary>
        /// 端跳值高度
        /// </summary>
        [SugarColumn(ColumnDescription = "端跳值高度")]
        public string EndRunoutHeight { get; set; }

        /// <summary>
        /// 1400 TQ
        /// </summary>
        [SugarColumn(ColumnDescription = "1400 TQ", DefaultValue = " ")]
        public string TQ_1400 { get; set; }

        /// <summary>
        /// 1400 TQ
        /// </summary>
        [SugarColumn(ColumnDescription = "1400 M/HIGH", DefaultValue = " ")]
        public string M_HIGH_1400 { get; set; }

        /// <summary>
        /// 1600 P/M1400=ABSSINGLE MAX
        /// </summary>
        [SugarColumn(ColumnDescription = "1600 P/M1400=ABSSINGLE MAX", DefaultValue = " ")]
        public string P_1600_M1400_ABSSINGLE_MAX { get; set; }

        /// <summary>
        /// 1600 P/M1400=ABSSINGLE min
        /// </summary>
        [SugarColumn(ColumnDescription = "1600 P/M1400=ABSSINGLE min", DefaultValue = " ")]
        public string P_1600_M1400_ABSSINGLE_min { get; set; }

        /// <summary>
        /// 1600 P/M1400=ABSTOTAL
        /// </summary>
        [SugarColumn(ColumnDescription = "1600 P/M1400=ABSTOTAL", DefaultValue = " ")]
        public string P_1600_M1400_ABSTOTAL { get; set; }

        /// <summary>
        /// 1600 P/M1400=ABSTOOTH
        /// </summary>
        [SugarColumn(ColumnDescription = "1600 P/M1400=ABSTOOTH", DefaultValue = " ")]
        public string P_1600_M1400_ABSTOOTH { get; set; }

        /// <summary>
        /// 振动检测结果
        /// </summary>
        [SugarColumn(ColumnDescription = "振动检测结果", DefaultValue = " ")]
        public string VibrationDetectionResults { get; set; }

        /// <summary>
        /// 振动有效值
        /// </summary>
        [SugarColumn(ColumnDescription = "振动有效值", DefaultValue = " ")]
        public string VibrationRMS { get; set; }

        /// <summary>
        /// 振动有效值
        /// </summary>
        [SugarColumn(ColumnDescription = "振动峰值", DefaultValue = " ")]
        public string VibrationPeak { get; set; }

        /// <summary>
        /// 跳动检测值
        /// </summary>
        [SugarColumn(ColumnDescription = "跳动检测值", DefaultValue = " ")]
        public string RunoutValue { get; set; }

        /// <summary>
        /// 扁平度
        /// </summary>
        [SugarColumn(ColumnDescription = "扁平度", DefaultValue = " ")]
        public string Flatness { get; set; }

        /// <summary>
        /// 实测间隙
        /// </summary>
        [SugarColumn(ColumnDescription = "实测间隙", DefaultValue = " ")]
        public string ActualGap { get; set; }

        /// <summary>
        /// 1150 GONO CHECK
        /// </summary>
        [SugarColumn(ColumnDescription = "1150 GONO CHECK", DefaultValue = " ")]
        public string GONO_CHECK_1150 { get; set; }

        /// <summary>
        ///扭矩
        /// </summary>
        [SugarColumn(ColumnDescription = "扭矩", DefaultValue = " ")]
        public string Torou { get; set; }
    }
}
