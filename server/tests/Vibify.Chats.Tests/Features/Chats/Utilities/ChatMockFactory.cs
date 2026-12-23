using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Domain.Features.Chats.Helpers;

namespace Vibify.Chats.Tests.Features.Chats.Utilities;

public static class ChatMockFactory
{
	public static IChatIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new ChatIncludeBuilderFactory(new ChatIncludeDescriptorFactory());
	}
}
