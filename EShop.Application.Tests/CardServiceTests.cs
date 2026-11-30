using EShop.Application.Services;
using Xunit;

namespace EShop.Application.Tests
{
    public class CardServiceTests
    {
        [Fact]
        public void ValidateCard_ValidNumber_ReturnsTrue()
        {
            // Arrange
            var service = new CardService();
            string cardNumber = "4111111111111111";

            // Act
            bool result = service.ValidateCard(cardNumber);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void ValidateCard_InvalidChecksum_ReturnsFalse()
        {
            // Arrange
            var service = new CardService();
            string cardNumber = "4111111111111112";

            // Act
            bool result = service.ValidateCard(cardNumber);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData("4111 1111 1111 1111")]
        [InlineData("4111-1111-1111-1111")]
        [InlineData("4111-1111 1111-1111")]
        public void ValidateCard_NumberWithSeparators_ReturnsTrue(
            string cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            bool result = service.ValidateCard(cardNumber);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("---")]
        [InlineData(" - - ")]
        [InlineData(null)]
        public void ValidateCard_EmptyNumber_ReturnsFalse(
            string? cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            bool result = service.ValidateCard(cardNumber);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData("411111111111111A")]
        [InlineData("abcdefghijklmnop")]
        [InlineData("4111.1111.1111.1111")]
        [InlineData("4111@1111@1111@1111")]
        public void ValidateCard_InvalidCharacters_ReturnsFalse(
            string cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            bool result = service.ValidateCard(cardNumber);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData("400000000002")]
        [InlineData("40000000000000000002")]
        public void ValidateCard_InvalidLength_ReturnsFalse(
            string cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            bool result = service.ValidateCard(cardNumber);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData("4222222222222")]
        [InlineData("4111111111111111")]
        [InlineData("4000000000000000006")]
        public void ValidateCard_ValidLength_ReturnsTrue(
            string cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            bool result = service.ValidateCard(cardNumber);

            // Assert
            Assert.True(result);
        }
    

    [Theory]
        [InlineData("3497 7965 8312 797", "American Express")]
        [InlineData("345-470-784-783-010", "American Express")]
        [InlineData("378523393817437", "American Express")]
        [InlineData("4024-0071-6540-1778", "Visa")]
        [InlineData("4532 2080 2150 4434", "Visa")]
        [InlineData("4532289052809181", "Visa")]
        [InlineData("5530016454538418", "MasterCard")]
        [InlineData("5551561443896215", "MasterCard")]
        [InlineData("5131208517986691", "MasterCard")]
        public void GetCardType_KnownNumber_ReturnsExpectedType(
    string cardNumber, string expected)
        {
            // Arrange
            var service = new CardService();

            // Act
            string result = service.GetCardType(cardNumber);

            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("6011111111111117", "Discover")]
        [InlineData("3530111333300000", "JCB")]
        [InlineData("30569309025904", "Diners Club")]
        [InlineData("6759649826438453", "Maestro")]
        public void GetCardType_OtherIssuer_ReturnsExpectedType(
            string cardNumber, string expected)
        {
            // Arrange
            var service = new CardService();

            // Act
            string result = service.GetCardType(cardNumber);

            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("9111111111111111")]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        [InlineData("abcdefghijk")]
        [InlineData("4111")]
        [InlineData("---")]
        [InlineData("41111111111111111111")]
        public void GetCardType_UnknownNumber_ReturnsUnknown(
            string? cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            string result = service.GetCardType(cardNumber);

            // Assert
            Assert.Equal("Unknown", result);
        }

        [Theory]
        [InlineData("4222222222222")]
        [InlineData("4111111111111111")]
        [InlineData("4000000000000000006")]
        public void GetCardType_VisaWithValidLength_ReturnsVisa(
            string cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            string result = service.GetCardType(cardNumber);

            // Assert
            Assert.Equal("Visa", result);
        }

        [Theory]
        [InlineData("2221000000000000")]
        [InlineData("2720000000000000")]
        public void GetCardType_MasterCardRangeBoundary_ReturnsMasterCard(
            string cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            string result = service.GetCardType(cardNumber);

            // Assert
            Assert.Equal("MasterCard", result);
        }

        [Theory]
        [InlineData("2220000000000000")]
        [InlineData("2721000000000000")]
        public void GetCardType_OutsideMasterCardRange_ReturnsUnknown(
            string cardNumber)
        {
            // Arrange
            var service = new CardService();

            // Act
            string result = service.GetCardType(cardNumber);

            // Assert
            Assert.Equal("Unknown", result);
        }
    }
}