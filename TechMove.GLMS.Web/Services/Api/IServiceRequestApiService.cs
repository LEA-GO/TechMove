using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.Services.Api
{
    public interface IServiceRequestApiService
    {
        Task<IReadOnlyList<ServiceRequestDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ServiceRequestDto> CreateAsync(CreateServiceRequestDto dto, CancellationToken cancellationToken = default);
        Task<CurrencyConversionResultDto?> GetConversionAsync(decimal usd, CancellationToken cancellationToken = default);
    }
}
