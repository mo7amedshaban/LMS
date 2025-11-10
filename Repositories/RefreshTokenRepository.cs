using Microsoft.EntityFrameworkCore;
using my_api.Data;
using my_api.Models;

namespace my_api.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _db;

    public RefreshTokenRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(RefreshToken token)
    {
        await _db.RefreshTokens.AddAsync(token);
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await _db.RefreshTokens
            .Include(t => t.AppUser)
            .SingleOrDefaultAsync(t => t.Token == token);
    }

    public Task UpdateAsync(RefreshToken token)
    {
        _db.RefreshTokens.Update(token);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}

