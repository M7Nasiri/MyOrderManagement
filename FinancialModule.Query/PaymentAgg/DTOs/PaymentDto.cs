using System;
using System.Collections.Generic;
using System.Text;

namespace FinancialModule.Query.PaymentAgg.DTOs
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get;  set; }
        public Guid UserId { get; set; }
        public decimal Amount { get;  set; }
        public DateTime PaymentDate { get; set; }
    }
}
