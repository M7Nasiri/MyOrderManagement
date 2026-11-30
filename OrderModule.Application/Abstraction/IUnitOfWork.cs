using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Application.Abstraction
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
