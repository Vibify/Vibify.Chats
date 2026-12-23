using Vibify.Chats.Domain.Features.Chats.Helpers;

namespace Vibify.Chats.Domain.Features.Chats.Abstractions;

public interface IChatIncludeBuilderFactory
{
	public ChatIncludeBuilder Create();
}
