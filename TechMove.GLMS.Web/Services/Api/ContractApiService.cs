using System.Net;
using System.Net.Http.Json;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.Services.Api
{
    public class ContractApiService : IContractApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ContractApiService> _logger;

        public ContractApiService(HttpClient httpClient, ILogger<ContractApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IReadOnlyList<ContractDto>> GetAllAsync(ContractFilterDto filter, CancellationToken cancellationToken = default)
        {
            var query = new List<string>();
            if (filter.Status.HasValue) query.Add($"Status={filter.Status.Value}");
            if (filter.StartFrom.HasValue) query.Add($"StartFrom={filter.StartFrom.Value:yyyy-MM-dd}");
            if (filter.EndTo.HasValue) query.Add($"EndTo={filter.EndTo.Value:yyyy-MM-dd}");
            var url = "api/contracts" + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);

            try
            {
                var contracts = await _httpClient.GetFromJsonAsync<List<ContractDto>>(url, cancellationToken);
                return contracts ?? new List<ContractDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to fetch contracts.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "Contracts are currently unavailable.");
            }
        }

        public async Task<IReadOnlyList<ContractDto>> GetAvailableAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var contracts = await _httpClient.GetFromJsonAsync<List<ContractDto>>("api/contracts/available", cancellationToken);
                return contracts ?? new List<ContractDto>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to fetch available contracts.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "Contracts are currently unavailable.");
            }
        }

        public async Task<ContractDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/contracts/{id}", cancellationToken);
                if (response.StatusCode == HttpStatusCode.NotFound) return null;
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ContractDetailsDto>(cancellationToken: cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to fetch contract {Id}.", id);
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "Contract details are currently unavailable.");
            }
        }

        public async Task<ContractDto> CreateAsync(CreateContractDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/contracts", dto, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(cancellationToken);
                    throw new ApiException(response.StatusCode, $"Failed to create contract: {body}");
                }

                return (await response.Content.ReadFromJsonAsync<ContractDto>(cancellationToken: cancellationToken))!;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Create contract call failed.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "The contract service is unavailable.");
            }
        }

        public async Task<ContractDto?> UpdateStatusAsync(int id, ContractStatusUpdateDto dto, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"api/contracts/{id}/status", dto, cancellationToken);
                if (response.StatusCode == HttpStatusCode.NotFound) return null;
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ContractDto>(cancellationToken: cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Update contract status failed.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "The contract service is unavailable.");
            }
        }

        public async Task<byte[]?> DownloadAgreementAsync(string relativePath, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/files/agreement?path={Uri.EscapeDataString(relativePath)}", cancellationToken);
                if (response.StatusCode == HttpStatusCode.NotFound) return null;
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsByteArrayAsync(cancellationToken);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Download agreement failed.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "The file service is unavailable.");
            }
        }

        public async Task<FileUploadResultDto> UploadAgreementAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                using var stream = file.OpenReadStream();
                var streamContent = new StreamContent(stream);
                streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType ?? "application/octet-stream");
                content.Add(streamContent, "file", file.FileName);

                var response = await _httpClient.PostAsync("api/files/agreement", content, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(cancellationToken);
                    throw new ApiException(response.StatusCode, $"File upload failed: {body}");
                }

                return (await response.Content.ReadFromJsonAsync<FileUploadResultDto>(cancellationToken: cancellationToken))!;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Upload agreement failed.");
                throw new ApiException(HttpStatusCode.ServiceUnavailable, "The file service is unavailable.");
            }
        }
    }
}
