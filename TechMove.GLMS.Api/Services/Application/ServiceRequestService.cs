using TechMove.GLMS.Api.Repositories;
using TechMove.GLMS.Api.Services.Currency;
using TechMove.GLMS.Api.Services.Requests;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Services.Application
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IServiceRequestRepository _serviceRequestRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IServiceRequestFactory _factory;
        private readonly CurrencyConversionService _currencyConversionService;

        public ServiceRequestService(
            IServiceRequestRepository serviceRequestRepository,
            IContractRepository contractRepository,
            IServiceRequestFactory factory,
            CurrencyConversionService currencyConversionService)
        {
            _serviceRequestRepository = serviceRequestRepository;
            _contractRepository = contractRepository;
            _factory = factory;
            _currencyConversionService = currencyConversionService;
        }

        public async Task<IReadOnlyList<ServiceRequestDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var requests = await _serviceRequestRepository.GetAllAsync(cancellationToken);
            return requests.Select(MapToDto).ToList();
        }

        public async Task<ServiceRequestDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var request = await _serviceRequestRepository.GetByIdAsync(id, cancellationToken);
            return request == null ? null : MapToDto(request);
        }

        public async Task<ServiceRequestDto> CreateAsync(CreateServiceRequestDto dto, CancellationToken cancellationToken = default)
        {
            var contract = await _contractRepository.GetByIdAsync(dto.ContractId, includeServiceRequests: false, cancellationToken)
                           ?? throw new KeyNotFoundException($"Contract {dto.ContractId} not found.");

            var costZar = await _currencyConversionService.ConvertUsdToZarAsync(dto.CostUsd, cancellationToken);
            var request = _factory.Create(contract, dto.Description, dto.CostUsd, costZar);

            var saved = await _serviceRequestRepository.AddAsync(request, cancellationToken);
            return MapToDto(saved);
        }

        private static ServiceRequestDto MapToDto(ServiceRequest sr) => new()
        {
            Id = sr.Id,
            ContractId = sr.ContractId,
            ContractDisplay = sr.Contract != null
                ? $"Contract #{sr.Contract.Id} ({sr.Contract.Client?.Name})"
                : $"Contract #{sr.ContractId}",
            Description = sr.Description,
            CostUsd = sr.CostUsd,
            CostZar = sr.CostZar,
            Status = sr.Status
        };
    }
}
