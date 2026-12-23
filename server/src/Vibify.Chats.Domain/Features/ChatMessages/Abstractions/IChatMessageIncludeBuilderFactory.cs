using Vibify.Chats.Domain.Features.ChatMessages.Helpers;

namespace Vibify.Chats.Domain.Features.ChatMessages.Abstractions;

public interface IChatMessageIncludeBuilderFactory
{
	public ChatMessageIncludeBuilder Create();
}
