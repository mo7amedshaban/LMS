using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using my_api.DTOs;
using my_api.Models;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace my_api.Controllers
{
    [Route("api/auth/[action]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
         private readonly UserManager<AppUser> _userManager;
         private readonly IMapper _mapper;
         private readonly IConfiguration _configuration;

        public AccountController(UserManager<AppUser> userManager, IMapper mapper,IConfiguration configuration)
        {
            _userManager = userManager;
            _mapper = mapper;
            _configuration = configuration;
        }
        
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = _mapper.Map<AppUser>(dto);
            
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
            
                
                return StatusCode(201, new { Status = "Success", Message = "User created successfully" });
            }
            
            return StatusCode(500, new { Status = "Error", Errors = result.Errors.Select(e => e.Description) });
        }
        [HttpPost]

        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            var userRoles = await _userManager.GetRolesAsync(user);

            if (user is not null && await _userManager.CheckPasswordAsync(user, dto.Password))
            {
                // return Ok("Token");
                //payload Data
                //add Claim
                //add roles in Claim
                //SymatricKey
                //token
                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name , user.UserName!),
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
                };
                foreach (var role in userRoles)
                {
                    authClaims.Add(new Claim(ClaimTypes.Role, role));
                }
                var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    expires: DateTime.Now.AddHours(3), 
                    claims: authClaims,
                    signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
                return Ok(new
                {
                    token = tokenString,
                    expiration = token.ValidTo
                });
                
            }
            else
            {
                return Unauthorized();
            }
        }
    }
}
