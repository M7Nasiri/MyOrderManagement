using MediatR;
using OrderManagement.Shared.Contracts;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using OrderModule.Query.OrderAgg.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Query.OrderAgg.Query.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery,Result<OrderDto>>
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {

            if (request.RequestingUserId == Guid.Empty)
                return Result<OrderDto>.NewFailure("UserNotAuthenticated");
            var order = await _orderRepository.GetOrderById(request.OrderId, cancellationToken);

            if (order == null)
            {
                return Result<OrderDto>.NewFailure("OrderNotFound");
            }

            if (order.UserId != request.RequestingUserId)
            {
                return Result<OrderDto>.NewFailure("AccessDenied");
            }

            var itemsDto = order.Items.Select(oi => new OrderItemDto
            {
                Amount = oi.Amount,
                Id = oi.Id,
                ProductName = oi.ProductName,
                OrderId = oi.OrderId
            }).ToList();

            var dto = new OrderDto(order.Id, request.RequestingUserId, order.Status, itemsDto);
            return Result<OrderDto>.Success(dto);
        }
    }
}
