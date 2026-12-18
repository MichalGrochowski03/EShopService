using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EShopService.Sales.Domain.Identifiers;
using Xunit;

namespace EShopService.Sales.Domain.Tests;

public class IdentifierTests
{
    [Fact]
    public void Create_WhenOrderIdIsEmpty_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new OrderId(Guid.Empty));
    }

    [Fact]
    public void Create_WhenCustomerIdIsEmpty_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new CustomerId(Guid.Empty));
    }

    [Fact]
    public void Create_WhenProductIdIsEmpty_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new ProductId(Guid.Empty));
    }

    [Fact]
    public void Create_WhenPaymentIdIsEmpty_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => new PaymentId(Guid.Empty));
    }

    [Fact]
    public void New_WhenOrderIdIsGenerated_ReturnsNonEmptyGuid()
    {
        // Act
        var orderId = OrderId.New();

        // Assert
        Assert.NotEqual(Guid.Empty, orderId.Value);
    }

    [Fact]
    public void Equals_WhenIdentifiersHaveSameValue_ReturnsTrue()
    {
        // Arrange
        var id = Guid.NewGuid();
        var first = new OrderId(id);
        var second = new OrderId(id);

        // Assert
        Assert.Equal(first, second);
    }
}