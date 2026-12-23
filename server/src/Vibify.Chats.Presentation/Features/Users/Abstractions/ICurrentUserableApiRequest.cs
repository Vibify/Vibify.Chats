namespace Vibify.Chats.Presentation.Features.Users.Abstractions;

public interface ICurrentUserableApiRequest
{
	public string CurrentUserId { get; }
}
