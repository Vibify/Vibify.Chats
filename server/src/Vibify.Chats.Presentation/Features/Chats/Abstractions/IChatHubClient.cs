using Vibify.Chats.Domain.Features.Chats.Models.Requests;

namespace Vibify.Chats.Presentation.Features.Chats.Abstractions;

public interface IChatHubClient
{
	public Task Added(ChatAddedNotificationRequest request);
}
