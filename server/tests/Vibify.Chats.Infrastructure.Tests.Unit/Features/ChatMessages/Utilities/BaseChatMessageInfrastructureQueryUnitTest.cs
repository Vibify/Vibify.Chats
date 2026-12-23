using Vibify.Chats.Domain.Features.ChatMessages.Abstractions;
using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Infrastructure.Features.ChatMessages.Abstractions;
using Vibify.Chats.Tests.Features.ChatMessages.Utilities;
using Vibify.Chats.Tests.Features.Chats.Utilities;

namespace Vibify.Chats.Infrastructure.Tests.Unit.Features.ChatMessages.Utilities;

public abstract class BaseChatMessageInfrastructureQueryUnitTest : BaseChatMessageQueryTest
{
	protected IChatMessageFluent Fluent { get; }

	protected IChatMessageCollection Collection { get; }

	protected IChatMessageResponseFluent ResponseFluent { get; }

	protected IChatMessageCacheHandler MessageCacheHandler { get; }

	protected IChatIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected IChatMessageIncludeBuilderFactory MessageIncludeBuilderFactory { get; }

	protected BaseChatMessageInfrastructureQueryUnitTest()
	{
		Fluent = ChatMessageInfrastructureMockFactory.CreateFluent();
		Collection = ChatMessageInfrastructureMockFactory.CreateCollection();
		ResponseFluent = ChatMessageInfrastructureMockFactory.CreateResponseFluent();
		MessageCacheHandler = ChatMessageInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = ChatMockFactory.CreateIncludeBuilderFactory();
		MessageIncludeBuilderFactory = ChatMessageMockFactory.CreateIncludeBuilderFactory();
	}
}
