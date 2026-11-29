using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace MyOrderManagement.Shared.Domain.Events
{
    public class IntegrationEvent
    {
        public Guid EventId { get; }
        public DateTime CreationDate { get; }

        public IntegrationEvent()
        {
            EventId = Guid.NewGuid();
            CreationDate = DateTime.Now;
        }
    }
}
