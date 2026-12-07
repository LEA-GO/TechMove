using TechMove.GLMS.Shared.DTOs;

namespace TechMove.GLMS.Api.Services.Auth
{
    public interface IAuthService
    {
        LoginResponseDto? Authenticate(LoginRequestDto request);
    }
}
