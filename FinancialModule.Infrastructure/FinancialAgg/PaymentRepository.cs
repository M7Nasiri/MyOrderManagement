using System;
using System.Collections.Generic;
using System.Text;
using FinancialModule.Domain.Entities;
using FinancialModule.Domain.Entities.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FinancialModule.Infrastructure.FinancialAgg
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly FinancialDbContext _Context;

        public PaymentRepository(FinancialDbContext context)
        {
            _Context = context;
        }

        public Task<List<Payment>> GetPaymentsByUserId(Guid userId, CancellationToken token)
        {
            return _Context.Payments.AsNoTracking().Where(p => p.UserId == userId).ToListAsync(token);
        }

        public void Add(Payment payment)
        {
            _Context.Add(payment);
        }
    }
}
