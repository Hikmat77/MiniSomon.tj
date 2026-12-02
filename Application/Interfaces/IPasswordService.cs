using Domain.Entities;

namespace Application.Interfaces;

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User user, string password, out bool needsRehash);
}
