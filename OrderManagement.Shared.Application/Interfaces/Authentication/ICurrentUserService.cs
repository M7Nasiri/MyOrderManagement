using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Shared.Application.Interfaces.Authentication
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }
        bool IsAuthenticated { get; }
    }
}
