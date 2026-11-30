using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using FinancialModule.Query.PaymentAgg.DTOs;
using MediatR;
using OrderManagement.Shared.Contracts;

namespace FinancialModule.Query.PaymentAgg.Query.GetAllPayment
{
    public record GetAllPaymentByUserIdQuery(Guid UserId) : IRequest<Result<List<PaymentDto>>>;
}
