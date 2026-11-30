using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderModule.Domain.Entities.OrderAgg;

namespace OrderModule.Infrastructure.OrderAgg
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedNever();

            builder.Property(c => c.UserId)
                .IsRequired(false);

            builder.Property(c => c.Status)
                .HasConversion<string>();

            builder.Navigation(c => c.Items)
                .HasField("_items")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.OwnsMany(c => c.Items, item =>
            {
                item.ToTable("OrderItems");
                item.WithOwner().HasForeignKey("OrderId");

                item.HasKey(oi => oi.Id);
                item.Property(oi => oi.Id).ValueGeneratedNever(); ;

            });

            builder.HasIndex(c => c.UserId)
                .HasFilter("[CustomerId] IS NOT NULL");
        }
    }
}
