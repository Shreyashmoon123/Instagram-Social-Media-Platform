namespace Instagram.Application.Features.Users.DTOs;

public class UpdateProfileRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? Website { get; set; }
}