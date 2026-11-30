using OrderModule.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using OrderManagement.Shared.Contracts;

namespace OrderModule.Application.Order.Repository
{
    public interface ICacheOrderRepository
    {
        Task<Result<List<OrderDto>>> GetOrdersByUserId(
            Guid userId,
            CancellationToken cancellationToken);
    }
}
