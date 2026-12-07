using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using TechMove.GLMS.Api.Services.FileHandling;

namespace TechMove.GLMS.Tests
{
    public class FileServiceTests
    {
        [Fact]
        public async Task SavePdfAsync_ShouldThrow_WhenFileIsNullOrEmpty()
        {
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.SetupGet(e => e.ContentRootPath).Returns(Path.GetTempPath());

            var loggerMock = new Mock<ILogger<FileService>>();
            var service = new FileService(envMock.Object, loggerMock.Object);

            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.Length).Returns(0);

            Func<Task> action = async () => await service.SavePdfAsync(fileMock.Object);

            await action.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*PDF file is required*");
        }

        [Fact]
        public async Task SavePdfAsync_ShouldThrow_WhenExtensionIsNotPdf()
        {
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.SetupGet(e => e.ContentRootPath).Returns(Path.GetTempPath());

            var loggerMock = new Mock<ILogger<FileService>>();
            var service = new FileService(envMock.Object, loggerMock.Object);

            var bytes = new byte[] { 1, 2, 3, 4 };
            using var stream = new MemoryStream(bytes);
            IFormFile file = new FormFile(stream, 0, bytes.Length, "Data", "document.exe");

            Func<Task> action = async () => await service.SavePdfAsync(file);

            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Only PDF files are allowed*");
        }

        [Fact]
        public async Task SavePdfAsync_ShouldReturnRelativePath_WhenPdfIsValid()
        {
            var tempRoot = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempRoot);

            var envMock = new Mock<IWebHostEnvironment>();
            envMock.SetupGet(e => e.ContentRootPath).Returns(tempRoot);

            var loggerMock = new Mock<ILogger<FileService>>();
            var service = new FileService(envMock.Object, loggerMock.Object);

            var bytes = new byte[] { 1, 2, 3, 4, 5 };
            using var stream = new MemoryStream(bytes);
            IFormFile file = new FormFile(stream, 0, bytes.Length, "Data", "agreement.pdf");

            var result = await service.SavePdfAsync(file);

            result.Should().StartWith("uploads/");
            var fullPath = service.GetAbsolutePath(result);
            File.Exists(fullPath).Should().BeTrue();

            Directory.Delete(tempRoot, true);
        }
    }
}
