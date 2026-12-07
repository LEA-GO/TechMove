namespace TechMove.GLMS.Api.Services.Currency
{
    public class CurrencyConversionService
    {
        private readonly ICurrencyStrategy _strategy;

        public CurrencyConversionService(ICurrencyStrategy strategy)
        {
            _strategy = strategy;
        }

        public async Task<decimal> ConvertUsdToZarAsync(decimal usdAmount, CancellationToken cancellationToken = default)
        {
            if (usdAmount <= 0)
                throw new ArgumentException("USD amount must be greater than zero.", nameof(usdAmount));

            var rate = await _strategy.GetUsdToZarRateAsync(cancellationToken);
            return Math.Round(usdAmount * rate, 2, MidpointRounding.AwayFromZero);
        }

        public async Task<(decimal Zar, decimal Rate)> ConvertWithRateAsync(decimal usdAmount, CancellationToken cancellationToken = default)
        {
            if (usdAmount <= 0)
                throw new ArgumentException("USD amount must be greater than zero.", nameof(usdAmount));

            var rate = await _strategy.GetUsdToZarRateAsync(cancellationToken);
            var zar = Math.Round(usdAmount * rate, 2, MidpointRounding.AwayFromZero);
            return (zar, rate);
        }
    }
}
