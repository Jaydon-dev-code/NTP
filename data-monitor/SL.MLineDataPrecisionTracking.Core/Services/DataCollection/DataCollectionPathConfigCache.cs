using System;
using System.Collections.Generic;

namespace SL.MLineDataPrecisionTracking.Core.Services.DataCollection
{
    /// <summary>
    /// 数据采集路径内存缓存：
    /// 服务启动（InitAsync）时从数据库加载；客户端保存时同步更新；运行期只读内存，不再查库。
    /// </summary>
    public class DataCollectionPathConfigCache
    {
        private readonly Dictionary<string, string> _paths =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private readonly object _lock = new object();

        /// <summary>
        /// 获取路径，未初始化返回 null
        /// </summary>
        public string Get(string serviceId)
        {
            if (string.IsNullOrWhiteSpace(serviceId))
            {
                return null;
            }

            lock (_lock)
            {
                return _paths.TryGetValue(serviceId, out var path) ? path : null;
            }
        }

        /// <summary>
        /// 设置/更新路径（客户端保存时调用，与数据库写入同步）
        /// </summary>
        public void Set(string serviceId, string basePath)
        {
            if (string.IsNullOrWhiteSpace(serviceId))
            {
                return;
            }

            lock (_lock)
            {
                _paths[serviceId] = basePath ?? string.Empty;
            }
        }

        /// <summary>
        /// 移除指定服务的缓存
        /// </summary>
        public void Remove(string serviceId)
        {
            if (string.IsNullOrWhiteSpace(serviceId))
            {
                return;
            }

            lock (_lock)
            {
                _paths.Remove(serviceId);
            }
        }

        /// <summary>
        /// 是否已初始化
        /// </summary>
        public bool Contains(string serviceId)
        {
            if (string.IsNullOrWhiteSpace(serviceId))
            {
                return false;
            }

            lock (_lock)
            {
                return _paths.ContainsKey(serviceId);
            }
        }
    }
}
