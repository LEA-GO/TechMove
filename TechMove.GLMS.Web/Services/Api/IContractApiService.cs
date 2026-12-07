using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.Services.Api
{
    public interface IContractApiService
    {
        Task<IReadOnlyList<ContractDto>> GetAllAsync(ContractFilterDto filter, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ContractDto>> GetAvailableAsync(CancellationToken cancellationToken = default);
        Task<ContractDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ContractDto> CreateAsync(CreateContractDto dto, CancellationToken cancellationToken = default);
        Task<ContractDto?> UpdateStatusAsync(int id, ContractStatusUpdateDto dto, CancellationToken cancellationToken = default);
        Task<byte[]?> DownloadAgreementAsync(string relativePath, CancellationToken cancellationToken = default);
        Task<FileUploadResultDto> UploadAgreementAsync(IFormFile file, CancellationToken cancellationToken = default);
    }
}
