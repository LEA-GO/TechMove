namespace TechMove.GLMS.Api.Services.Currency
{
    public interface ICurrencyStrategy
    {
        Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default);
    }
}
