using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EShopService.Sales.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration
    : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", "sales");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedNever();

        builder.Property(o => o.CustomerId)
            .IsRequired();

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(o => o.DeliveryMethod)
            .HasMaxLength(100);

        builder.Ignore(o => o.TotalAmount);

        builder.OwnsMany(o => o.Items, itemBuilder =>
        {
            itemBuilder.ToTable("OrderItems", "sales");

            itemBuilder.WithOwner()
                .HasForeignKey("OrderId");

            itemBuilder.HasKey(
                "OrderId",
                "ProductId");

            itemBuilder.Property(i => i.ProductId)
                .ValueGeneratedNever();

            itemBuilder.Property(i => i.ProductName)
                .HasMaxLength(200)
                .IsRequired();

            itemBuilder.Property(i => i.UnitPrice)
                .HasPrecision(18, 2);

            itemBuilder.Property(i => i.Quantity)
                .IsRequired();

            itemBuilder.Ignore(i => i.LineTotal);
        });

        builder.Navigation(o => o.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}