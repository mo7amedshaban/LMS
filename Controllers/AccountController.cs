using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using my_api.DTOs;
using my_api.Models;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;
using my_api.Services;

namespace my_api.Controllers;

[Route("api/auth/[action]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly IMapper _mapper;
    private readonly UserManager<AppUser> _userManager;
    private readonly IAuthService _authService;

    public AccountController(UserManager<AppUser> userManager, IMapper mapper, IConfiguration configuration, IAuthService authService)
    {
        _userManager = userManager;
        _mapper = mapper;
        _configuration = configuration;
        _authService = authService;
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = _mapper.Map<AppUser>(dto);

        var result = await _userManager.CreateAsync(user, dto.Password);


        if (result.Succeeded)
            //await _userManager.AddToRoleAsync(user, "Admin");
            return StatusCode(201, new { Status = "Success", Message = "User created successfully" });

        return StatusCode(500, new { Status = "Error", Errors = result.Errors.Select(e => e.Description) });
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var token = await _authService.LoginAsync(dto);
        if (token is null) return Unauthorized();
        return Ok(token);
    }

    [HttpPost]
    public async Task<IActionResult> Refresh(RefreshRequestDto dto)
    {
        var token = await _authService.RefreshAsync(dto);
        if (token is null) return Unauthorized();
        return Ok(token);
    }

    [HttpPost]
    public async Task<IActionResult> Revoke(RefreshRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RefreshToken)) return BadRequest();
        await _authService.RevokeAsync(dto.RefreshToken);
        return NoContent();
    }
}