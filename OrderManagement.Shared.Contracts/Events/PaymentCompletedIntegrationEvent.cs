using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Shared.Contracts.Events
{
    public record PaymentCompletedIntegrationEvent(Guid OrderId, Guid PaymentId);
}
