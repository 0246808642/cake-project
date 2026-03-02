using LojaBolo.Application.DTOs;
using LojaBolo.Application.Interfaces;
using LojaBolo.Infrastructure.Identity;
using LojaBolo.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;

namespace LojaBolo.Infrastructure.Auth;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenService _jwtTokenService;
    private readonly ICustomerService _customerService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        JwtTokenService jwtTokenService,
        ICustomerService customerService)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
        _customerService = customerService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _userManager.FindByEmailAsync(request.Email) is not null)
            throw new InvalidOperationException($"Email '{request.Email}' is already registered.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description);
            throw new InvalidOperationException(string.Join("; ", errors));
        }

        await _userManager.AddToRoleAsync(user, "Customer");
        await _customerService.CreateProfileAsync(user.Id, request.FullName, request.Phone, ct);

        var (accessToken, refreshToken, expiresAt) = await _jwtTokenService.GenerateTokensAsync(user);
        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponse(accessToken, refreshToken, expiresAt, user.Id, user.Email!, user.FullName, roles);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!await _userManager.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var (accessToken, refreshToken, expiresAt) = await _jwtTokenService.GenerateTokensAsync(user);
        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponse(accessToken, refreshToken, expiresAt, user.Id, user.Email!, user.FullName, roles);
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        var principal = _jwtTokenService.GetPrincipalFromExpiredToken(request.AccessToken)
            ?? throw new UnauthorizedAccessException("Invalid access token.");

        var userId = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                     ?? principal.FindFirst("sub")?.Value
            ?? throw new UnauthorizedAccessException("Invalid token claims.");

        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedAccessException("User not found.");

        if (user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var (accessToken, refreshToken, expiresAt) = await _jwtTokenService.GenerateTokensAsync(user);
        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponse(accessToken, refreshToken, expiresAt, user.Id, user.Email!, user.FullName, roles);
    }

    public async Task RevokeTokenAsync(string userId, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedAccessException("User not found.");
        user.RefreshToken = null;
        user.RefreshTokenExpiresAt = null;
        await _userManager.UpdateAsync(user);
    }
}
