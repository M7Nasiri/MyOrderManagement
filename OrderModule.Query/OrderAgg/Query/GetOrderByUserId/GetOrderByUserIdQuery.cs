using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using MyOrderManagement.Shared.Domain;
using OrderManagement.Shared.Application;
using OrderManagement.Shared.Contracts;
using OrderModule.Query.OrderAgg.DTOs;

namespace OrderModule.Query.OrderAgg.Query.GetOrderByUserId
{
    public record GetOrderByUserIdQuery(Guid RequestingUserId) : IRequest<Result<OrderDto>>;
}
