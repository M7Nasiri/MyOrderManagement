using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Shared.Contracts.Interfaces
{
    public interface IMyCacheService
    {
        Task<T?> GetAsync<T>(
            string key,
            CancellationToken cancellationToken = default);

        Task SetAsync<T>(
            string key,
            T value,
            TimeSpan expiration,
            CancellationToken cancellationToken = default);

        Task RemoveAsync(
            string key,
            CancellationToken cancellationToken = default);
    }
}
