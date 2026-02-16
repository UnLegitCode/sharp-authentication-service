using AuthService.Models;

namespace AuthService.DataAccess;

public interface IUserDataAccessStrategy
{
    bool Exists(string username);
    
    User? GetUser(string username);

    void Insert(User user);
    
    void Update(User user);
}