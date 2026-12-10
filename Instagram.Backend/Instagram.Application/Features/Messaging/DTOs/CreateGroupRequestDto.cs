namespace Instagram.Application.Features.Messaging.DTOs;

public class CreateGroupRequestDto
{
    public string GroupName { get; set; } = string.Empty;
    public List<Guid> MemberUserIds { get; set; } = new();
}