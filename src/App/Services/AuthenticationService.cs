using AuthService.DataAccess;
using AuthService.Exceptions;
using AuthService.Models;

namespace AuthService.Services;

public class AuthenticationService(IUserDataAccessStrategy dataAccessStrategy, PasswordHashService passwordHashService)
{
    public bool IsRegistered(string username) => dataAccessStrategy.Exists(username);

    public void Register(string username, string password)
    {
        if (dataAccessStrategy.Exists(username))
        {
            throw new UserAlreadyExists();
        }
        
        var user = new User
        {
            Username = username,
            PasswordHash = passwordHashService.HashPassword(password)
        };
        
        dataAccessStrategy.Insert(user);
    }

    public bool Verify(string username, string password)
    {
        var user = dataAccessStrategy.GetUser(username) ?? throw new UserNotFoundException();

        return passwordHashService.VerifyPassword(password, user.PasswordHash!);
    }

    public void ChangePassword(string username, string currentPassword, string newPassword)
    {
        var user = dataAccessStrategy.GetUser(username) ?? throw new UserNotFoundException();

        if (!passwordHashService.VerifyPassword(currentPassword, user.PasswordHash!))
        {
            throw new AuthenticationFailedException();
        }
        
        user.PasswordHash = passwordHashService.HashPassword(newPassword);
        
        dataAccessStrategy.Update(user);
    }
}