using System;
using System.Collections.Generic;
using System.Text;

namespace MyOrderManagement.Shared.Domain
{
    public class BaseEntity
    {
        public Guid Id { get; protected set; }
    }
}
