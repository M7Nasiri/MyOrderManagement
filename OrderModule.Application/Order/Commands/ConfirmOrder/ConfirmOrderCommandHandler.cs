using MediatR;
using MyOrderManagement.Shared.Domain.Exceptions;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using MassTransit;
using OrderManagement.Shared.Contracts.Events;
using OrderManagement.Shared.Contracts;
using OrderModule.Application.Abstraction;

namespace OrderModule.Application.Order.Commands.ConfirmOrder
{
    public class ConfirmOrderCommandHandler : IRequestHandler<ConfirmOrderCommand,Result>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPublishEndpoint _publishEndpoint;
        public ConfirmOrderCommandHandler(
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService, IPublishEndpoint publishEndpoint)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _publishEndpoint = publishEndpoint;
        }
        public async Task<Result> Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId == Guid.Empty)
                return Result.Failure("User does not authenticated");

            var order = await _orderRepository.GetPendingOrderByUserId(currentUserId, cancellationToken);

            if (order == null)
            {
                throw new OrderManagementExceptions("You don't have any order");
            }

            var userId = order.UserId;
            if (userId != request.UserId)
                return Result.Failure("AccessDenied");

           

            order.Confirm();

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _publishEndpoint.Publish(new OrderConfirmedIntegrationEvent(
                order.Id,
                order.UserId,
                order.TotalAmount
            ), cancellationToken);


            return Result<Guid>.Success(order.Id);
        }
    }
}
