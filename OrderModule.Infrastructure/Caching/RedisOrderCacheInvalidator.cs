using OrderManagement.Shared.Contracts.Interfaces;
using OrderModule.Application.Abstraction;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Infrastructure.Caching
{
    public sealed class RedisOrderCacheInvalidator : IOrderCacheInvalidator
    {

        private readonly IMyCacheService _cacheService;

        public RedisOrderCacheInvalidator(IMyCacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public Task InvalidateUserCacheAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var cacheKey = $"orders:user:{userId:N}";
            return _cacheService.RemoveAsync(cacheKey, cancellationToken);
        }
    }
}
