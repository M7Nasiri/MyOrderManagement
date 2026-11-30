using System;
using System.Collections.Generic;
using System.Text;
using MyOrderManagement.Shared.Domain;
using MyOrderManagement.Shared.Domain.Exceptions;

namespace FinancialModule.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid OrderId { get; private set; }
        public Guid UserId { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime PaymentDate { get; private set; }

        private Payment()
        {
            
        }

        public Payment(Guid orderId,Guid userId,decimal amount)
        {
            Id = Guid.NewGuid();
            if (orderId == Guid.Empty)
                throw new OrderManagementDomainException("OrderId can not be null");
            if (userId == Guid.Empty)
                throw new OrderManagementDomainException("userId can not be null");

            OrderId = orderId;
            UserId = userId;
            Amount = amount;
            PaymentDate = DateTime.UtcNow;
        }

    }
}
