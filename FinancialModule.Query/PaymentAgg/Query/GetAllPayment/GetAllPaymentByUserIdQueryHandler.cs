using System;
using System.Collections.Generic;
using System.Text;
using FinancialModule.Domain.Entities.Repositories;
using FinancialModule.Query.PaymentAgg.DTOs;
using MediatR;
using MyOrderManagement.Shared.Domain.Exceptions;
using OrderManagement.Shared.Application.Interfaces.Authentication;
using OrderManagement.Shared.Contracts;

namespace FinancialModule.Query.PaymentAgg.Query.GetAllPayment
{
    public class GetAllPaymentByUserIdQueryHandler : 
        IRequestHandler<GetAllPaymentByUserIdQuery,Result<List<PaymentDto>>>
    {
        private readonly IPaymentRepository _repository;
        private readonly ICurrentUserService _currentUser;

        public GetAllPaymentByUserIdQueryHandler(IPaymentRepository repository, ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<Result<List<PaymentDto>>> Handle(GetAllPaymentByUserIdQuery request, CancellationToken cancellationToken)
        {

            var userId = _currentUser.UserId;
            if (userId != request.UserId)
               return Result<List<PaymentDto>>.NewFailure("AccessDenied");
            var payments = await _repository
                .GetPaymentsByUserId(request.UserId, cancellationToken);
            if (payments is null)
                throw new OrderManagementExceptions("You don't have any transaction");
            var dtos = new List<PaymentDto>();
            dtos = payments.Select(p => new PaymentDto()
            {
                Id = p.Id,
                Amount = p.Amount,
                UserId = p.UserId,
                OrderId = p.OrderId,
                PaymentDate = p.PaymentDate

            }).ToList();
            return Result<List<PaymentDto>>.Success(dtos);
        }
    }
}
