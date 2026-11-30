using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Query.OrderAgg.DTOs
{
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get;  set; }
        public string ProductName { get;  set; }
        public decimal Amount { get; set; }
    }
}
