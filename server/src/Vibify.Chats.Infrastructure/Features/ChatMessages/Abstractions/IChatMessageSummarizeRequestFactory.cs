using AIChatMessage = Microsoft.Extensions.AI.ChatMessage;

namespace Vibify.Chats.Infrastructure.Features.ChatMessages.Abstractions;

public interface IChatMessageSummarizeRequestFactory
{
	public AIChatMessage Create(ChatMessage chatMessage);
}
