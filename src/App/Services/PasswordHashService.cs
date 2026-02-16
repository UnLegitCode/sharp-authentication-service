namespace AuthService.Services;

using BCrypt.Net;

public class PasswordHashService(int hashRounds)
{
    public string HashPassword(string rawPassword) => BCrypt.EnhancedHashPassword(rawPassword, hashRounds);

    public bool VerifyPassword(string rawPassword, string expectedPasswordHash)
    {
        return BCrypt.EnhancedVerify(rawPassword, expectedPasswordHash);
    }
}