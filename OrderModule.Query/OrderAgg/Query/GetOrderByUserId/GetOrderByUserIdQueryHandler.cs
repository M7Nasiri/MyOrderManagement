using MediatR;
using OrderManagement.Shared.Application;
using System;
using System.Collections.Generic;
using System.Text;
using MyOrderManagement.Shared.Domain;
using OrderManagement.Shared.Contracts;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using OrderModule.Query.OrderAgg.DTOs;

namespace OrderModule.Query.OrderAgg.Query.GetOrderByUserId
{
    public class GetOrderByUserIdQueryHandler : IRequestHandler<GetOrderByUserIdQuery, Result<OrderDto>>
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrderByUserIdQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<Result<OrderDto>> Handle(GetOrderByUserIdQuery request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetPendingOrderByUserId(request.RequestingUserId, cancellationToken);

            if (order == null)
            {
                return Result<OrderDto>.NewFailure("This customer does n't have pending order");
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

            var dto = new OrderDto(order.Id,request.RequestingUserId, order.Status, itemsDto);
            return Result<OrderDto>.Success(dto);
        }
    }
}
