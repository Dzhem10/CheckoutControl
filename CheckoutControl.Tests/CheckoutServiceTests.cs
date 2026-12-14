using CheckoutControl.Core;
using Microsoft.VisualBasic;
using Moq;
using NUnit.Framework;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{
    // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);

        //Проверяваме 6та
        discountMock.Verify(x => x.GetDiscount(It.IsAny<string>()), Times.Never());
    }

    // ТУК ДОБАВЕТЕ СВОИТЕ ТЕСТОВЕ.
    // 1) [TestCase] за 99, 100 и 101

    // 1
    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]
    public void IsFreeDelivery_Test(decimal amount, bool expected)
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        bool actual = checkout.IsFreeDelivery(amount);

        Assert.That(actual, Is.EqualTo(expected));
    }
    // 2) Assert.Throws при отрицателна сума
    //2
    // return amount >=100m;

    // 3) Setup / Returns + Assert.That за промокод SAVE10

    //3
    [Test]
    public void IsFreeDelivery_NegativeAmount_ThrowsException()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(() => checkout.IsFreeDelivery(-1m));
    }
    // 4) Verify / Times.Once за SAVE10

    //4
    [Test]
    public void CalculateFinalPrice_Save10_Returns70()
    {
        var discountMock = new Mock<IDiscountService>();

        discountMock.Setup(x => x.GetDiscount("SAVE10"))
                    .Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        decimal actual = checkout.CalculateFinalPrice(80m, "SAVE10");

        Assert.That(actual, Is.EqualTo(70m));

        discountMock.Verify(x => x.GetDiscount("SAVE10"), Times.Once());


    }
    // 5) Verify / Times.Never за празен промокод
    // 5
    [Test]
    public void CalculateFinalPrice_EmptyCode_Returns80()
    {
        var discountMock = new Mock<IDiscountService>();

        var checkout = new CheckoutService(discountMock.Object);

        decimal actual = checkout.CalculateFinalPrice(80m, "");

        Assert.That(actual, Is.EqualTo(80m));

        discountMock.Verify(x => x.GetDiscount(It.IsAny<string>()),Times.Never());
    }

}
