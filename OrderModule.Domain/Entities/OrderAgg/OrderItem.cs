using System;
using System.Collections.Generic;
using System.Text;
using MyOrderManagement.Shared.Domain;
using MyOrderManagement.Shared.Domain.Exceptions;

namespace OrderModule.Domain.Entities.OrderAgg
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; private set; }
        public string ProductName { get;private set; }
        public decimal Amount { get;private set; }

        private OrderItem()
        {

        }
        public OrderItem(Guid orderId,string productName, decimal amount)
        {
            if (String.IsNullOrEmpty(productName))
                throw new OrderManagementDomainException("Product name cannot be empty!");

            if (orderId == Guid.Empty)
                throw new OrderManagementDomainException("Order id cannot be empty!");
            if(amount <=0)
                throw new OrderManagementDomainException("Amount cannot be zero or negative");
            Id = Guid.NewGuid();
            OrderId = orderId;
            ProductName = productName;
            Amount = amount;

            
        }

    }
}
