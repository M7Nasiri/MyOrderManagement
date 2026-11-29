using System;
using System.Collections.Generic;
using System.Text;

namespace MyOrderManagement.Shared.Domain.Exceptions
{
    public class OrderManagementDomainException : OrderManagementExceptions
    {
        public OrderManagementDomainException()
        {
            
        }
        public OrderManagementDomainException(string message) : base(message)
        {

        }
        
    }
}
