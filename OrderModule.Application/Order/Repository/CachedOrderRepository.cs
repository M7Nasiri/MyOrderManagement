using OrderManagement.Shared.Contracts.Interfaces;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using OrderManagement.Shared.Contracts;
using OrderModule.Application.DTOs;

namespace OrderModule.Application.Order.Repository
{
    public sealed class CachedOrderRepository : ICacheOrderRepository
    {
        private const string CacheVersionKey = "orders:cache-version";
        private static readonly TimeSpan OrdersCacheExpiration =
            TimeSpan.FromMinutes(5);

        private readonly IOrderRepository _decorated;
        private readonly IMyCacheService _cacheService;

        public CachedOrderRepository(
            IOrderRepository decorated,
            IMyCacheService cacheService)
        {
            _decorated = decorated;
            _cacheService = cacheService;
        }

        public async Task<Result<List<OrderDto>>> GetOrdersByUserId(
            Guid userId,
            CancellationToken cancellationToken)
        {
            var version = await GetOrCreateCacheVersionAsync(cancellationToken);

            var cacheKey = $"orders:user:{userId:N}:version:{version}";

            var cachedOrders = await _cacheService.GetAsync<List<OrderDto>>(
                cacheKey,
                cancellationToken);

            if (cachedOrders is not null)
                return Result<List<OrderDto>>.Success(cachedOrders);

            var orders = await _decorated.GetOrdersByUserId(
                userId,
                cancellationToken);

            var dto = orders.Select(o => new OrderDto()
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                Status = o.Status,
                UserId = o.UserId,
                Items = o.Items.Select(oi => new OrderItemDto()
                {
                    Id = oi.Id,
                    Amount = oi.Amount,
                    ProductName = oi.ProductName,
                    OrderId = oi.OrderId
                }).ToList()

            }).ToList();

            await _cacheService.SetAsync(
                cacheKey,
                dto,
                OrdersCacheExpiration,
                cancellationToken);

            return Result<List<OrderDto>>.Success(dto);
        }
        private async Task<string> GetOrCreateCacheVersionAsync(
            CancellationToken cancellationToken)
        {
            var version = await _cacheService.GetAsync<string>(
                CacheVersionKey,
                cancellationToken);

            if (!string.IsNullOrWhiteSpace(version))
                return version;

            version = Guid.NewGuid().ToString("N");

            await _cacheService.SetAsync(
                CacheVersionKey,
                version,
                TimeSpan.FromDays(365),
                cancellationToken);

            return version;
        }
    }
}
