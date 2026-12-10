using Domain.Entities;

namespace WebAPI.Services;

public interface ITokenService
{
    string CreateToken(User user, IList<string> roles);
}