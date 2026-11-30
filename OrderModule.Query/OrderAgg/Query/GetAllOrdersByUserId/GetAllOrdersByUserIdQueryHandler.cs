using MediatR;
using MyOrderManagement.Shared.Domain;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using MyOrderManagement.Shared.Domain.Exceptions;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderManagement.Shared.Contracts;
using OrderModule.Application.Order.Repository;
using OrderModule.Query.OrderAgg.DTOs;

namespace OrderModule.Query.OrderAgg.Query.GetAllOrdersByUserId
{
    public class GetAllOrdersByUserIdQueryHandler : 
        IRequestHandler<GetAllOrdersByUserIdQuery,Result<List<OrderDto>>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICacheOrderRepository _cacheOrderRepository;

        public GetAllOrdersByUserIdQueryHandler(IOrderRepository orderRepository
            , ICacheOrderRepository cacheOrderRepository)
        {
            _orderRepository = orderRepository;
            _cacheOrderRepository = cacheOrderRepository;
        }
        public async Task<Result<List<OrderDto>>> Handle(GetAllOrdersByUserIdQuery request, CancellationToken cancellationToken)
        {
            if (request.UserId == Guid.Empty)
                return Result<List<OrderDto>>.NewFailure("UserNotAuthenticated");
            var orders = await _cacheOrderRepository
                .GetOrdersByUserId(request.UserId, cancellationToken);


            var userId = orders.Value.Select(x => x.UserId).FirstOrDefault();

            if (orders.IsFailure || orders.Value.Count == 0)
                return Result<List<OrderDto>>.NewFailure("OrderNotFound");


            var orderDto = orders.Value.Select(o => new OrderDto()
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                Status = o.Status,
                UserId = o.UserId,
                Items = o.Items.Select(oi=>new OrderItemDto()
                {
                    Id = oi.Id,
                    Amount = oi.Amount,
                    ProductName = oi.ProductName,
                    OrderId = oi.OrderId
                }).ToList()

            }).ToList();

            return Result<List<OrderDto>>.Success(orderDto);

        }
    }
}
