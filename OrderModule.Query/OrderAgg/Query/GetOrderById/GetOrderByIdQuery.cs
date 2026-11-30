using MediatR;
using OrderManagement.Shared.Contracts;
using OrderModule.Query.OrderAgg.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Query.OrderAgg.Query.GetOrderById
{
    public record GetOrderByIdQuery(Guid OrderId, Guid RequestingUserId) : IRequest<Result<OrderDto>>;
}
