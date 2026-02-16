using AuthService.Models;

namespace AuthService.DataAccess;

public class InMemoryUserDataAccessStrategy : IUserDataAccessStrategy
{
    private readonly Dictionary<string, User> _users = new();
    
    public bool Exists(string username) => _users.ContainsKey(username);

    public User? GetUser(string username) => _users!.GetValueOrDefault(username, null);

    public void Insert(User user)
    {
        if (user.Username == null)
        {
            throw new ArgumentException("Can't insert user without username");
        }

        _users[user.Username] = user;
    }

    public void Update(User user) => Insert(user);
}