namespace AuthService.Dto;

public record PasswordChangeRequest(string Username, string CurrentPassword, string NewPassword);