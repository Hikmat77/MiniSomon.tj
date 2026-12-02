using System.Security.Cryptography;
using System.Text;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Services;

public sealed class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public string Hash(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool Verify(User user, string password, out bool needsRehash)
    {
        needsRehash = false;
        var result = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
        if (result != PasswordVerificationResult.Failed)
        {
            needsRehash = result == PasswordVerificationResult.SuccessRehashNeeded;
            return true;
        }

        if (user.Password.Length != 64 || !user.Password.All(Uri.IsHexDigit))
        {
            return false;
        }

        var expectedHash = Convert.FromHexString(user.Password);
        var legacyHash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        if (!CryptographicOperations.FixedTimeEquals(expectedHash, legacyHash))
        {
            return false;
        }

        needsRehash = true;
        return true;
    }
}
