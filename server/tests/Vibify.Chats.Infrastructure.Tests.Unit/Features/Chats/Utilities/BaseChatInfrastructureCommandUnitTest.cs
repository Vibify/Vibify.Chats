using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Infrastructure.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Utilities;

namespace Vibify.Chats.Infrastructure.Tests.Unit.Features.Chats.Utilities;

public abstract class BaseChatInfrastructureCommandUnitTest : BaseChatCommandTest
{
	protected IChatFluent Fluent { get; }

	protected IChatCollection Collection { get; }

	protected IChatCacheHandler CacheHandler { get; }

	protected IChatIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseChatInfrastructureCommandUnitTest()
	{
		Fluent = ChatInfrastructureMockFactory.CreateFluent();
		Collection = ChatInfrastructureMockFactory.CreateCollection();
		CacheHandler = ChatInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = ChatMockFactory.CreateIncludeBuilderFactory();
	}
}
