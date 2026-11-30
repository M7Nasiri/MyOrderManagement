using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Shared.Contracts.Events
{
    public record OrderConfirmedIntegrationEvent(Guid OrderId, Guid UserId, decimal TotalAmount);
}
