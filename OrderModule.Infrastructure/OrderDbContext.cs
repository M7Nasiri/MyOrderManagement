using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using OrderModule.Domain.Entities.OrderAgg;

namespace OrderModule.Infrastructure
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions options):base(options)
        {
            
        }

        public DbSet<Order> Orders { get; set; }
    }
}
