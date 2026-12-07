using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechMove.GLMS.Api.Services.FileHandling;
using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Controllers
{
    [ApiController]
    [Route("api/files")]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly IFileService _fileService;

        public FilesController(IFileService fileService)
        {
            _fileService = fileService;
        }


        [HttpPost("agreement")]
        [ProducesResponseType(typeof(FileUploadResultDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [RequestSizeLimit(20_000_000)]
        public async Task<IActionResult> UploadAgreement(IFormFile file, CancellationToken cancellationToken)
        {
            try
            {
                var savedPath = await _fileService.SavePdfAsync(file, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, new FileUploadResultDto
                {
                    RelativePath = savedPath,
                    FileName = file.FileName,
                    SizeBytes = file.Length
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("agreement")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadAgreement([FromQuery] string path, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(path))
                return BadRequest(new { message = "Path is required." });

            var bytes = await _fileService.ReadAsync(path, cancellationToken);
            if (bytes == null)
                return NotFound();

            return File(bytes, "application/pdf", Path.GetFileName(path));
        }
    }
}
