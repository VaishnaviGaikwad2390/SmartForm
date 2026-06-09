using SmartForm.Core.DTOs;
using SmartForm.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartForm.Api.Controllers;

// Controller responsible for authentication-related operations
[ApiController]
[Route("api/[controller]")]
public class SmartController : ControllerBase
{
    // Service used for user authentication and JWT token generation
    private readonly IAuthenticationService _authService;

    // Constructor with dependency injection
    public SmartController(IAuthenticationService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Authenticate user credentials and return a JWT bearer token.
    /// </summary>

    // POST: api/Auth/login
    [HttpPost("login")]

    // Allow access without authentication
    [AllowAnonymous]

    // Returns LoginResponseDto when authentication is successful
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]

    // Returns 401 Unauthorized when credentials are invalid
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        // Validate user credentials through AuthService
        var result = await _authService.LoginAsync(request, cancellationToken);

        // Return Unauthorized if authentication fails
        if (result == null)
            return Unauthorized(new { message = "Invalid username or password." });

        // Return JWT token and user details on successful login
        return Ok(result);
    }
}