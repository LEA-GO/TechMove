using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Web.Services.Api
{
    public interface IAuthApiService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    }
}
