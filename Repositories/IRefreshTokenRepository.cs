using System.Threading.Tasks;
using my_api.Models;

namespace my_api.Repositories;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token); // Add a new refresh token
    Task<RefreshToken?> GetByTokenAsync(string token); // Get a refresh token by its token string
    Task UpdateAsync(RefreshToken token); // Update an existing refresh token
    Task SaveChangesAsync(); // Save changes to the database
}

