using OrderManagement.Shared.Contracts.Interfaces;
using OrderModule.Application.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Infrastructure.Caching
{
    public sealed class RedisOrderCacheInvalidator : IOrderCacheInvalidator
    {
        private const string VersionKey = "orders:cache-version";

        private readonly IMyCacheService _cacheService;

        public RedisOrderCacheInvalidator(IMyCacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public Task InvalidateAsync(
            CancellationToken cancellationToken = default)
        {
            var newVersion = Guid.NewGuid().ToString("N");

            return _cacheService.SetAsync(
                VersionKey,
                newVersion,
                TimeSpan.FromDays(365),
                cancellationToken);
        }
    }
}
