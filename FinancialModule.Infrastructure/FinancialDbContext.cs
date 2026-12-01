using System;
using System.Collections.Generic;
using System.Text;
using FinancialModule.Application.Abstraction;
using FinancialModule.Domain.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace FinancialModule.Infrastructure
{
    public class FinancialDbContext : DbContext,IUnitOfWork
    {
        public FinancialDbContext(DbContextOptions<FinancialDbContext> options):base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinancialDbContext).Assembly);
            modelBuilder.AddInboxStateEntity();
            modelBuilder.AddOutboxMessageEntity();
            modelBuilder.AddOutboxStateEntity();
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Payment> Payments { get; set; }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

    }
}
