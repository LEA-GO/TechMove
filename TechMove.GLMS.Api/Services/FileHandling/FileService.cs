using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace TechMove.GLMS.Api.Services.FileHandling
{
    public class FileService : IFileService
    {
        private const string UploadsFolder = "uploads";
        private const long MaxBytes = 20 * 1024 * 1024;

        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileService> _logger;

        public FileService(IWebHostEnvironment environment, ILogger<FileService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string> SavePdfAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("A PDF file is required.", nameof(file));

            if (file.Length > MaxBytes)
                throw new InvalidOperationException("File exceeds the 20 MB upload limit.");

            var extension = Path.GetExtension(file.FileName);
            if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Only PDF files are allowed.");

            var uploadsRoot = Path.Combine(_environment.ContentRootPath, UploadsFolder);
            Directory.CreateDirectory(uploadsRoot);

            var safeName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var absolutePath = Path.Combine(uploadsRoot, safeName);

            await using (var fs = new FileStream(absolutePath, FileMode.CreateNew))
            {
                await file.CopyToAsync(fs, cancellationToken);
            }

            _logger.LogInformation("Saved agreement PDF {File}", safeName);
            return $"{UploadsFolder}/{safeName}";
        }

        public async Task<byte[]?> ReadAsync(string relativePath, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return null;

            var fullPath = GetAbsolutePath(relativePath);
            if (!File.Exists(fullPath))
                return null;

            return await File.ReadAllBytesAsync(fullPath, cancellationToken);
        }

        public string GetAbsolutePath(string relativePath)
        {
            var normalized = relativePath.Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(_environment.ContentRootPath, normalized);
        }
    }
}
