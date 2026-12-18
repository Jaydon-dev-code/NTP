using System;
using SqlSugar;

namespace SL.MLineDataPrecisionTracking.Models.Entities
{
    /// <summary>
    /// 数据采集路径配置表
    /// </summary>
    [SugarTable("DataCollectionPathConfig")]
    public class Tb_DataCollectionPathConfig
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        /// <summary>
        /// 服务ID（对应服务类名，如 Dalian_Vibration）
        /// </summary>
        [SugarColumn(ColumnDescription = "服务ID")]
        public string ServiceId { get; set; }

        /// <summary>
        /// 数据根目录（客户端选择的目录，其下按 yyyy-MM\M-d.xlsx 组织）
        /// </summary>
        [SugarColumn(ColumnDescription = "数据根目录")]
        public string BasePath { get; set; }

        /// <summary>
        /// 最后操作时间
        /// </summary>
        [SugarColumn(ColumnDescription = "最后操作时间")]
        public DateTime LastOperationTime { get; set; }

        /// <summary>
        /// 最后操作人
        /// </summary>
        [SugarColumn(ColumnDescription = "最后操作人")]
        public string LastOperator { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(ColumnDescription = "备注")]
        public string Remark { get; set; }
    }
}
