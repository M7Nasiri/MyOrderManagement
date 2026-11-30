using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialModule.Domain.Entities.Repositories
{
    public interface IPaymentRepository
    {
        Task<List<Payment>> GetPaymentsByUserId(Guid userId, CancellationToken token);
        void Add(Payment payment);
        Task<Payment?> GetByOrderId(Guid orderId, CancellationToken token);
    }
}
