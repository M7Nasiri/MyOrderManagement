using MediatR;
using OrderModule.Domain.Entities.OrderAgg.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderManagement.Shared.Contracts;
using OrderModule.Application.Abstraction;

namespace OrderModule.Application.Order.Commands.AddItem
{
    internal class AddItemCommandHandler : IRequestHandler<AddItemCommand,Result<Guid>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public AddItemCommandHandler(
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<Guid>> Handle(AddItemCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId == Guid.Empty)
                return Result<Guid>.NewFailure("User does not authenticated");

            var order = await _orderRepository.GetPendingOrderByUserId(currentUserId, cancellationToken);

            if (order == null)
            {
                order = new Domain.Entities.OrderAgg.Order(currentUserId);
                _orderRepository.Add(order);
            }

            var userId = order.UserId;
            if (userId != currentUserId)
                return Result<Guid>.NewFailure("AccessDenied");

           

            order.AddItem(request.ProductName, request.Amount);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<Guid>.Success(order.Id);
        }
    }
}
