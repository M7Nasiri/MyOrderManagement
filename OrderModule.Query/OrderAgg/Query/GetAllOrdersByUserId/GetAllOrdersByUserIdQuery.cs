using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using MyOrderManagement.Shared.Domain;
using OrderManagement.Shared.Contracts;
using OrderModule.Query.OrderAgg.DTOs;

namespace OrderModule.Query.OrderAgg.Query.GetAllOrdersByUserId
{
    public record GetAllOrdersByUserIdQuery(Guid UserId) : IRequest<Result<List<OrderDto>>>;
}
