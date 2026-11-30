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
            if (request.UserId == Guid.Empty)
                return Result<List<PaymentDto>>.NewFailure("UserNotAuthenticated");

            var payments = await _repository
                .GetPaymentsByUserId(request.UserId, cancellationToken);

            if (payments is null)
                return Result<List<PaymentDto>>.NewFailure("NotFound");

            var userId = payments.Select(x => x.UserId).FirstOrDefault();

            if (payments.Count == 0 && userId==Guid.Empty)
                return Result<List<PaymentDto>>.NewFailure("Empty");


          

            var dtos = payments.Select(p => new PaymentDto()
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
