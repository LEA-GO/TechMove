using TechMove.GLMS.Api.Repositories;
using TechMove.GLMS.Api.Services.Contracts;
using TechMove.GLMS.Shared.DTOs;
using TechMove.GLMS.Shared.Models;

namespace TechMove.GLMS.Api.Services.Application
{
    public class ContractService : IContractService
    {
        private readonly IContractRepository _contractRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IContractBuilder _contractBuilder;

        public ContractService(
            IContractRepository contractRepository,
            IClientRepository clientRepository,
            IContractBuilder contractBuilder)
        {
            _contractRepository = contractRepository;
            _clientRepository = clientRepository;
            _contractBuilder = contractBuilder;
        }

        public async Task<IReadOnlyList<ContractDto>> GetAllAsync(ContractFilterDto filter, CancellationToken cancellationToken = default)
        {
            var contracts = await _contractRepository.GetAllAsync(filter, cancellationToken);
            return contracts.Select(MapToDto).ToList();
        }

        public async Task<ContractDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var contract = await _contractRepository.GetByIdAsync(id, includeServiceRequests: true, cancellationToken);
            if (contract == null) return null;

            var dto = new ContractDetailsDto
            {
                Id = contract.Id,
                ClientId = contract.ClientId,
                ClientName = contract.Client?.Name ?? string.Empty,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status,
                ServiceLevel = contract.ServiceLevel,
                SignedAgreementPath = contract.SignedAgreementPath,
                ServiceRequestCount = contract.ServiceRequests.Count,
                ServiceRequests = contract.ServiceRequests.Select(sr => new ServiceRequestDto
                {
                    Id = sr.Id,
                    ContractId = sr.ContractId,
                    ContractDisplay = $"Contract #{sr.ContractId}",
                    Description = sr.Description,
                    CostUsd = sr.CostUsd,
                    CostZar = sr.CostZar,
                    Status = sr.Status
                }).ToList()
            };
            return dto;
        }

        public async Task<ContractDto> CreateAsync(CreateContractDto dto, CancellationToken cancellationToken = default)
        {
            var client = await _clientRepository.GetByIdAsync(dto.ClientId, cancellationToken)
                         ?? throw new InvalidOperationException($"Client {dto.ClientId} not found.");

            var contract = _contractBuilder
                .SetClient(client.Id)
                .SetDates(dto.StartDate, dto.EndDate)
                .SetStatus(dto.Status)
                .SetServiceLevel(dto.ServiceLevel)
                .SetSignedAgreementPath(dto.SignedAgreementPath)
                .Build();

            var saved = await _contractRepository.AddAsync(contract, cancellationToken);
            return MapToDto(saved);
        }

        public async Task<ContractDto?> UpdateStatusAsync(int id, ContractStatusUpdateDto dto, CancellationToken cancellationToken = default)
        {
            var updated = await _contractRepository.UpdateStatusAsync(id, dto.Status, cancellationToken);
            return updated == null ? null : MapToDto(updated);
        }

        public async Task<IReadOnlyList<ContractDto>> GetAvailableForRequestsAsync(CancellationToken cancellationToken = default)
        {
            var contracts = await _contractRepository.GetAvailableForRequestsAsync(cancellationToken);
            return contracts.Select(MapToDto).ToList();
        }

        private static ContractDto MapToDto(Contract contract) => new()
        {
            Id = contract.Id,
            ClientId = contract.ClientId,
            ClientName = contract.Client?.Name ?? string.Empty,
            StartDate = contract.StartDate,
            EndDate = contract.EndDate,
            Status = contract.Status,
            ServiceLevel = contract.ServiceLevel,
            SignedAgreementPath = contract.SignedAgreementPath,
            ServiceRequestCount = contract.ServiceRequests?.Count ?? 0
        };
    }
}
