using System;
using System.Collections.Generic;
using System.Text;
using FinancialModule.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialModule.Infrastructure.FinancialAgg
{
    internal class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedNever();

            builder.Property(c => c.UserId)
                .IsRequired(false);

            builder.Property(c => c.OrderId)
                .IsRequired(false);


            builder.HasIndex(c => c.UserId)
                .HasFilter("[CustomerId] IS NOT NULL");

            builder.HasIndex(c => c.OrderId)
                .HasFilter("[OrderId] IS NOT NULL");
        }
    }
}
