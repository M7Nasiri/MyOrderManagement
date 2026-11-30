using MediatR;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using MyOrderManagement.Shared.Domain.Exceptions;
using OrderManagement.Shared.Contracts;
using OrderModule.Application.Abstraction;

namespace OrderModule.Application.Order.Commands.RemoveItem
{
    public class RemoveItemCommandHandler : IRequestHandler<RemoveItemCommand,Result>
    {

        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public RemoveItemCommandHandler(
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result> Handle(RemoveItemCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId == Guid.Empty)
                return Result.Failure("UserNotAuthenticated");

            var order = await _orderRepository.GetPendingOrderByUserId(currentUserId, cancellationToken);


            if (order == null)
            {
                return Result.Failure("PendingOrderNotFound");
            }

            var userId = order.UserId;
            if (userId != currentUserId)
                return Result.Failure("AccessDenied");

            if(order.Items.FirstOrDefault(o=>o.Id ==request.ItemId) == null)
                return Result.Failure("OrderItemNotFound");
            order.RemoveItem(request.ItemId);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
    }
}
