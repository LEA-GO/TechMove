using FluentAssertions;
using Moq;
using TechMove.GLMS.Api.Services.Currency;

namespace TechMove.GLMS.Tests
{
    public class CurrencyConversionServiceTests
    {
        [Fact]
        public async Task ConvertUsdToZarAsync_ShouldReturnRoundedConvertedAmount()
        {
            var strategyMock = new Mock<ICurrencyStrategy>();
            strategyMock
                .Setup(s => s.GetUsdToZarRateAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(18.50m);

            var service = new CurrencyConversionService(strategyMock.Object);

            var result = await service.ConvertUsdToZarAsync(100m);

            result.Should().Be(1850.00m);
        }

        [Fact]
        public async Task ConvertUsdToZarAsync_ShouldThrow_WhenUsdAmountIsZero()
        {
            var strategyMock = new Mock<ICurrencyStrategy>();
            var service = new CurrencyConversionService(strategyMock.Object);

            Func<Task> action = async () => await service.ConvertUsdToZarAsync(0m);

            await action.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*greater than zero*");
        }

        [Fact]
        public async Task ConvertUsdToZarAsync_ShouldThrow_WhenUsdAmountIsNegative()
        {
            var strategyMock = new Mock<ICurrencyStrategy>();
            var service = new CurrencyConversionService(strategyMock.Object);

            Func<Task> action = async () => await service.ConvertUsdToZarAsync(-5m);

            await action.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*greater than zero*");
        }
    }
}
