using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace my_api.Models;

public class AppUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    // collection navigation for refresh tokens
    public List<RefreshToken> RefreshTokens { get; set; } = new();
}