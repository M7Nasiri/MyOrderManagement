using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialModule.Domain.Entities
{
    public class Payment
    {
        public Guid OrderId { get; private set; }
        public Guid UserId { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime PaymentDate { get; private set; }

    }
}
