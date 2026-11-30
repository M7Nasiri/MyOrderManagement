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
        private readonly FinancialDbContext _context;

        public PaymentRepository(FinancialDbContext context)
        {
            _context = context;
        }

        public Task<List<Payment>> GetPaymentsByUserId(Guid userId, CancellationToken token)
        {
            return _context.Payments.AsNoTracking().Where(p => p.UserId == userId).ToListAsync(token);
        }

        public void Add(Payment payment)
        {
            _context.Add(payment);
        }

        public async Task<Payment?> GetByOrderId(Guid orderId, CancellationToken token)
        {
            return await _context.Payments.FirstOrDefaultAsync(x => x.OrderId == orderId, token);
        }
    }
}
