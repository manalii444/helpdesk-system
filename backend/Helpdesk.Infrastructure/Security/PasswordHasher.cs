using Helpdesk.Application.Security;
using Microsoft.AspNetCore.Identity;

namespace Helpdesk.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    private readonly Microsoft.AspNetCore.Identity.PasswordHasher<object>
        _passwordHasher = new();

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(new object(), password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            new object(),
            hashedPassword,
            providedPassword
        );

        return result != PasswordVerificationResult.Failed;
    }
}