namespace SecureOrderAPI.DTOs;


public record RegisterRequest(string UserName, string Email, string Password);
public record AuthResponse(string Token, DateTime ExpiresAt);
public record LoginRequest(string UserNameOrEmail, string Password);