using System;
using System.Collections.Generic;
using System.Text;
using OrderModule.Domain.Consts;


namespace OrderModule.Domain.Entities.OrderAgg.Repositories
{
    public interface IOrderRepository
    {
        Task<Order?> GetPendingOrderByUserId(Guid userId, CancellationToken cancellationToken);
        Task<Order?> GetOrderById(Guid id, CancellationToken cancellationToken);
        Task<List<Order>> GetOrdersByUserId(Guid userId, CancellationToken cancellationToken);

        void Add(Order order);

        Task ChangeStatus(Guid orderId, Guid userId, OrderStatus status, CancellationToken token);




    }
}
