using Microsoft.Extensions.Caching.Distributed;
using OrderManagement.Shared.Contracts.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace OrderModule.Infrastructure.Caching
{
    public sealed class RedisCacheService : IMyCacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly JsonSerializerOptions _jsonOptions;

        public RedisCacheService(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<T?> GetAsync<T>(
            string key,
            CancellationToken cancellationToken = default)
        {
            var bytes = await _distributedCache.GetAsync(key, cancellationToken);

            if (bytes is null || bytes.Length == 0)
                return default;

            try
            {
                return JsonSerializer.Deserialize<T>(bytes, _jsonOptions);
            }
            catch (JsonException)
            {
                await _distributedCache.RemoveAsync(key, cancellationToken);
                return default;
            }
        }

        public async Task SetAsync<T>(
            string key,
            T value,
            TimeSpan expiration,
            CancellationToken cancellationToken = default)
        {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(value, _jsonOptions);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            await _distributedCache.SetAsync(
                key,
                bytes,
                options,
                cancellationToken);
        }

        public Task RemoveAsync(
            string key,
            CancellationToken cancellationToken = default)
        {
            return _distributedCache.RemoveAsync(key, cancellationToken);
        }
    }
}
