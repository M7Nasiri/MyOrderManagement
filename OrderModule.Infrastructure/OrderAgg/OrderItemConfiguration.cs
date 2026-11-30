using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderModule.Domain.Entities.OrderAgg;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderModule.Infrastructure.OrderAgg
{
    internal class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");

            builder.HasKey(oi => oi.Id);
            builder.Property(oi => oi.Id)
                .ValueGeneratedNever();

            builder.Property(oi => oi.ProductName)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(oi => oi.Amount)
                .HasPrecision(18, 2);
        }
    }
}
