using System;
using System.Collections.Generic;
using System.Text;

namespace MyOrderManagement.Shared.Domain.Exceptions
{
    public class OrderManagementExceptions : Exception
    {
        public OrderManagementExceptions()
        {
        }

        public OrderManagementExceptions(string message)
            : base(message)
        {
        }

    }
}
