using System.Threading.Tasks;
using my_api.DTOs;

namespace my_api.Services;

public interface IAuthService
{
    Task<TokenDto?> LoginAsync(LoginDto dto);
    Task RegisterAsync(RegisterDto dto);
    Task<TokenDto?> RefreshAsync(RefreshRequestDto dto); // Refresh the access token using the given refresh token
    Task RevokeAsync(string refreshToken); // Delete the given refresh token
}

