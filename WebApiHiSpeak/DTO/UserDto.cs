namespace WebApiHiSpeak.DTO;

public class UserDto
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? DateRegistration { get; set; }
}