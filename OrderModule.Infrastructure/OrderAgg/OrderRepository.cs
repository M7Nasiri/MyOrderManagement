using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using OrderModule.Domain.Consts;
using OrderModule.Domain.Entities.OrderAgg;
using OrderModule.Domain.Entities.OrderAgg.Repositories;

namespace OrderModule.Infrastructure.OrderAgg
{
    public class OrderRepository :IOrderRepository
    {
        private readonly OrderDbContext _context;


        public Task<Order?> GetPendingOrderByUserId(Guid userId, CancellationToken cancellationToken)
        {
            return _context.Orders.FirstOrDefaultAsync(o => o.UserId == userId && o.Status == OrderStatus.Pending);
        }

        public Task<List<Order>> GetOrdersByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return _context.Orders.Where(o => o.UserId == userId).ToListAsync(cancellationToken);
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public void UpdateStatus(Guid orderId)
        {
            //_context.Orders.Update(order);
            _context.Orders.Where(o=>o.Id == orderId).ExecuteUpdate(setters=>setters
            .SetProperty(o=>o.Status,OrderStatus.Confirmed));
        }
    }
}
