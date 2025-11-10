using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using my_api.DTOs;
using my_api.Models;
using my_api.Repositories;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;
using AutoMapper;

namespace my_api.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly IRefreshTokenRepository _refreshRepo;
    private readonly IMapper _mapper;

    public AuthService(UserManager<AppUser> userManager, IConfiguration configuration, IRefreshTokenRepository refreshRepo, IMapper mapper)
    {
        _userManager = userManager;
        _configuration = configuration;
        _refreshRepo = refreshRepo;
        _mapper = mapper;
    }

    private RefreshToken GenerateRefreshToken(string userId)
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return new RefreshToken
        {
            Token = Convert.ToBase64String(randomBytes),
            Expires = DateTime.UtcNow.AddDays(7),
            Created = DateTime.UtcNow,
            AppUserId = userId
        };
    }

    private JwtSecurityToken BuildJwtToken(AppUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        foreach (var role in roles) claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        return new JwtSecurityToken(
            _configuration["Jwt:Issuer"],
            _configuration["Jwt:Audience"],
            expires: DateTime.UtcNow.AddHours(3),
            claims: claims,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );
    }

    public async Task<TokenDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        var jwt = BuildJwtToken(user, roles);
        var jwtString = new JwtSecurityTokenHandler().WriteToken(jwt);

        var refresh = GenerateRefreshToken(user.Id);
        await _refreshRepo.AddAsync(refresh);
        await _refreshRepo.SaveChangesAsync();

        return new TokenDto
        {
            Token = jwtString,
            RefreshToken = refresh.Token,
            Expiration = jwt.ValidTo
        };
    }

    public async Task RegisterAsync(RegisterDto dto)
    {
        // Use AutoMapper to map RegisterDto -> AppUser (MappingProfile already maps Email -> UserName)
        var user = _mapper.Map<AppUser>(dto);
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
    }

    public async Task<TokenDto?> RefreshAsync(RefreshRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RefreshToken)) return null;
        var existing = await _refreshRepo.GetByTokenAsync(dto.RefreshToken);
        if (existing is null || !existing.IsActive) return null;

        existing.Revoked = DateTime.UtcNow;
        var newRefresh = GenerateRefreshToken(existing.AppUserId);
        existing.ReplacedByToken = newRefresh.Token;
        await _refreshRepo.AddAsync(newRefresh);
        await _refreshRepo.UpdateAsync(existing);
        await _refreshRepo.SaveChangesAsync();

        var user = existing.AppUser!;
        var roles = await _userManager.GetRolesAsync(user);
        var newJwt = BuildJwtToken(user, roles);
        var newJwtString = new JwtSecurityTokenHandler().WriteToken(newJwt);

        return new TokenDto
        {
            Token = newJwtString,
            RefreshToken = newRefresh.Token,
            Expiration = newJwt.ValidTo
        };
    }

    public async Task RevokeAsync(string refreshToken)
    {
        var token = await _refreshRepo.GetByTokenAsync(refreshToken);
        if (token is null) return;
        if (!token.IsRevoked) token.Revoked = DateTime.UtcNow;
        await _refreshRepo.UpdateAsync(token);
        await _refreshRepo.SaveChangesAsync();
    }
}
