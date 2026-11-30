using MediatR;
using MyOrderManagement.Shared.Domain;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using MyOrderManagement.Shared.Domain.Exceptions;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderManagement.Shared.Contracts;
using OrderModule.Query.OrderAgg.DTOs;

namespace OrderModule.Query.OrderAgg.Query.GetAllOrdersByUserId
{
    public class GetAllOrdersByUserIdQueryHandler : 
        IRequestHandler<GetAllOrdersByUserIdQuery,Result<List<OrderDto>>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetAllOrdersByUserIdQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public async Task<Result<List<OrderDto>>> Handle(GetAllOrdersByUserIdQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId != request.UserId)
                return Result<List<OrderDto>>.NewFailure("AccessDenied");

            var orders = await _orderRepository.GetOrdersByUserId(request.UserId, cancellationToken);

            if (orders is null)
                throw new OrderManagementExceptions("You don't have any order");
            var orderDto = new List<OrderDto>();

            orderDto = orders.Select(o => new OrderDto()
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
