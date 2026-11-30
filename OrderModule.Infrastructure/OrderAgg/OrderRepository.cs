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

        public OrderRepository(OrderDbContext context)
        {
            _context = context;
        }


        public Task<Order?> GetPendingOrderByUserId(Guid userId, CancellationToken cancellationToken)
        {
            return _context.Orders.Include(o=>o.Items)
                .FirstOrDefaultAsync(o => o.UserId == userId && o.Status == OrderStatus.Pending,cancellationToken);
        }

        public Task<Order?> GetOrderById(Guid id, CancellationToken cancellationToken)
        {
            return _context.Orders.Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id,cancellationToken);
        }

        public Task<List<Order>> GetOrdersByUserId(Guid userId, CancellationToken cancellationToken)
        {
            return _context.Orders.Include(o => o.Items)
                .AsNoTracking().Where(o => o.UserId == userId).ToListAsync(cancellationToken);
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public void ChangeStatus(Guid orderId,OrderStatus status)
        {
            _context.Orders.Where(o => o.Id == orderId).ExecuteUpdate(setters => setters
                .SetProperty(o => o.Status, status));
        }

      
    }
}
