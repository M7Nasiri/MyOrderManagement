using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Application.Abstraction
{
    public interface IOrderCacheInvalidator
    {
        Task InvalidateUserCacheAsync(Guid userId, CancellationToken cancellationToken = default);

    }
}
