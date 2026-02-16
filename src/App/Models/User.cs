namespace AuthService.Models;

public class User
{
    public string? Username { get; init; }
    public string? PasswordHash { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
}