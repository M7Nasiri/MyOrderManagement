using System;
using System.Collections.Generic;
using System.Text;


namespace OrderModule.Domain.Entities.OrderAgg.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> GetPendingOrderByUserId(Guid userId, CancellationToken cancellationToken);
        Task<List<Order>> GetOrdersByUserIdAsync(Guid userId, CancellationToken cancellationToken);

        void Add(Order order);

        void Update(Order order);


    }
}
