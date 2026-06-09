using SmartForm.Core.DTOs;

namespace SmartForm.Core.Interfaces;

public interface IAuthenticationService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}
