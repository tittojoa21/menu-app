using MenuApi.Entities;

namespace MenuApi.Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
