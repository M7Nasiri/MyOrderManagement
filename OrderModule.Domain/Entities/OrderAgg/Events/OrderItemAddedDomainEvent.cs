using MyOrderManagement.Shared.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Domain.Entities.OrderAgg.Events
{
    public record OrderItemAddedDomainEvent(Guid OrderId, string ProductName) : IDomainEvent;
}
