using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Aggregates;
using EShopService.Sales.Domain.Identifiers;
using EShopService.Sales.Domain.ValueObjects;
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
            .HasConversion(
                id => id.Value,
                value => new OrderId(value))
            .ValueGeneratedNever();

        builder.Property(o => o.CustomerId)
            .HasConversion(
                id => id.Value,
                value => new CustomerId(value))
            .IsRequired();

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Ignore(o => o.DeliveryMethod);
        builder.Ignore(o => o.DeliveryFee);

        builder.OwnsOne(o => o.Delivery, delivery =>
        {
            delivery.Property(d => d.Method)
                .HasConversion<string>()
                .HasColumnName("DeliveryMethod")
                .HasMaxLength(32)
                .IsRequired();

            delivery.OwnsOne(d => d.Fee, fee =>
            {
                fee.Property(f => f.Amount)
                    .HasColumnName("DeliveryFee")
                    .HasPrecision(18, 2);

                fee.Property(f => f.Currency)
                    .HasColumnName("DeliveryCurrency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            delivery.Navigation(d => d.Fee)
                .IsRequired();
        });

        builder.Navigation(o => o.Delivery)
            .IsRequired(false);

        builder.Ignore(o => o.TotalAmount);
        builder.Property(o => o.SubmittedTotalAmount)
    .HasPrecision(18, 2)
    .IsRequired(false);

        builder.OwnsMany(o => o.Items, itemBuilder =>
        {
            itemBuilder.ToTable("OrderItems", "sales");

            itemBuilder.WithOwner()
                .HasForeignKey("OrderId");

            itemBuilder.HasKey(
                "OrderId",
                "ProductId");

            itemBuilder.Property(i => i.ProductId)
                .HasConversion(
                    id => id.Value,
                    value => new ProductId(value))
                .ValueGeneratedNever();

            itemBuilder.Property(i => i.ProductName)
                .HasMaxLength(200)
                .IsRequired();

            itemBuilder.Property(i => i.Quantity)
                .HasConversion(
                    quantity => quantity.Value,
                    value => new Quantity(value))
                .IsRequired();

            itemBuilder.OwnsOne(i => i.UnitPrice, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("UnitPrice")
                    .HasPrecision(18, 2);

                money.Property(m => m.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

            itemBuilder.Navigation(i => i.UnitPrice)
                .IsRequired();

            itemBuilder.Ignore(i => i.LineTotal);
        });

        builder.Navigation(o => o.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}