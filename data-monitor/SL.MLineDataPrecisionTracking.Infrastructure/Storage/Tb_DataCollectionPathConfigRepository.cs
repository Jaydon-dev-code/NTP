using System;
using System.Threading.Tasks;
using SL.MLineDataPrecisionTracking.Models.Entities;
using SqlSugar;

namespace SL.MLineDataPrecisionTracking.Infrastructure.Storage
{
    /// <summary>
    /// 数据采集路径配置仓储类
    /// </summary>
    public class Tb_DataCollectionPathConfigRepository : BaseRepository<Tb_DataCollectionPathConfig>
    {
        public Tb_DataCollectionPathConfigRepository(ISqlSugarClient dbContext) : base(dbContext)
        {
        }

        /// <summary>
        /// 根据服务ID获取路径配置
        /// </summary>
        public async Task<Tb_DataCollectionPathConfig> GetByServiceIdAsync(string serviceId)
        {
            return await _db
                .Queryable<Tb_DataCollectionPathConfig>()
                .FirstAsync(x => x.ServiceId == serviceId);
        }

        /// <summary>
        /// 保存路径配置（存在则更新，不存在则插入）
        /// </summary>
        public async Task<bool> SaveAsync(Tb_DataCollectionPathConfig config)
        {
            if (config == null || string.IsNullOrWhiteSpace(config.ServiceId))
            {
                return false;
            }

            config.LastOperationTime = DateTime.Now;

            var existing = await GetByServiceIdAsync(config.ServiceId);
            if (existing == null)
            {
                return await _db.Insertable(config).ExecuteCommandAsync() > 0;
            }

            existing.BasePath = config.BasePath;
            existing.LastOperationTime = config.LastOperationTime;
            existing.LastOperator = config.LastOperator;
            existing.Remark = config.Remark;

            return await _db.Updateable(existing).ExecuteCommandAsync() > 0;
        }
    }
}
