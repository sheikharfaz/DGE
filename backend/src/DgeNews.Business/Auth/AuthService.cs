using System.Security.Cryptography;
using System.Text;
using DgeNews.Contracts;
using DgeNews.DataAccess.Repositories;

namespace DgeNews.Business.Auth;

public interface IAuthService
{
    /// <returns>null when the credentials are wrong.</returns>
    LoginResponse? Login(string username, string password);
}

public sealed class AuthService(IUserRepository users, JwtTokenService tokens) : IAuthService
{
    public LoginResponse? Login(string username, string password)
    {
        var user = users.FindByUsername(username);

        // Always compare, even for an unknown user, so timing does not reveal which usernames exist.
        // Hashing first gives equal-length inputs for the constant-time comparison.
        var passwordMatches = CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(password)),
            SHA256.HashData(Encoding.UTF8.GetBytes(user?.Password ?? "")));

        if (user is null || !passwordMatches) return null;

        var issued = tokens.Create(user.Username);
        return new LoginResponse(issued.Token, issued.ExpiresAt, user.Username);
    }
}
