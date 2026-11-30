using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Application.Abstraction
{
    public interface IOrderCacheInvalidator
    {
        Task InvalidateAsync(CancellationToken cancellationToken = default);
    }
}
