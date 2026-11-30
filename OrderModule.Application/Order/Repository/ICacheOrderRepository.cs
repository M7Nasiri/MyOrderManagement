using OrderModule.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Application.Order.Repository
{
    public interface ICacheOrderRepository
    {
        Task<List<OrderDto>> GetOrdersByUserId(
            Guid userId,
            CancellationToken cancellationToken);
    }
}
