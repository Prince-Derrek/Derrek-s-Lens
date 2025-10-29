using dl.api.Models;

namespace dl.api.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
