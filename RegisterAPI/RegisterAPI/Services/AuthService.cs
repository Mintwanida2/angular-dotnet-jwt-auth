using Microsoft.EntityFrameworkCore;
using RegisterAPI.Data;
using RegisterAPI.Models;

namespace RegisterAPI.Services;

public interface IAuthService
{
    Task<(bool Success, string Message, User? User)> RegisterAsync(RegisterDto dto);
    Task<(bool Success, string Message, User? User)> LoginAsync(LoginDto dto);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(bool Success, string Message, User? User)> RegisterAsync(RegisterDto dto)
    {
        var exists = await _db.Users.AnyAsync(u => u.Username == dto.UserName);
        if (exists)
            return (false, "Username already exists.", null);

        var user = new User
        {
            Username = dto.UserName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return (true, "Registration successful.", user);
    }

    public async Task<(bool Success, string Message, User? User)> LoginAsync(LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.UserName);
        if (user == null)
            return (false, "Invalid username or password.", null);

        var valid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!valid)
            return (false, "Invalid username or password.", null);

        return (true, "Login successful.", user);
    }
}