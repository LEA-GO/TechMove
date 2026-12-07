using Microsoft.AspNetCore.Http;

namespace TechMove.GLMS.Api.Services.FileHandling
{
    public interface IFileService
    {
        Task<string> SavePdfAsync(IFormFile file, CancellationToken cancellationToken = default);
        Task<byte[]?> ReadAsync(string relativePath, CancellationToken cancellationToken = default);
        string GetAbsolutePath(string relativePath);
    }
}
