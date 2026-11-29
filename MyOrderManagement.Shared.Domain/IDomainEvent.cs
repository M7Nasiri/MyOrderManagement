using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace MyOrderManagement.Shared.Domain
{
    public interface IDomainEvent : INotification
    {
    }
}
