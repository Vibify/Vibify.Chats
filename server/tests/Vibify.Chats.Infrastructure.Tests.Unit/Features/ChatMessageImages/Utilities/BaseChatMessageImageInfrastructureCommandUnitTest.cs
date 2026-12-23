using Vibify.Chats.Infrastructure.Features.ChatMessageImages.Abstractions;
using Vibify.Chats.Infrastructure.Features.ChatMessages.Abstractions;
using Vibify.Chats.Infrastructure.Tests.Features.ChatMessageImages.Utilities;
using Vibify.Chats.Tests.Features.ChatMessageImages.Utilities;

namespace Vibify.Chats.Infrastructure.Tests.Unit.Features.ChatMessageImages.Utilities;

public abstract class BaseChatMessageImageInfrastructureCommandUnitTest : BaseChatMessageImageCommandTest
{
	protected IChatMessageImageFluent Fluent { get; }

	protected IChatMessageImageCollection Collection { get; }

	protected IChatMessageCacheHandler MessageCacheHandler { get; }

	protected BaseChatMessageImageInfrastructureCommandUnitTest()
	{
		Fluent = ChatMessageImageInfrastructureMockFactory.CreateFluent();
		Collection = ChatMessageImageInfrastructureMockFactory.CreateCollection();
		MessageCacheHandler = ChatMessageInfrastructureMockFactory.CreateCacheHandler();
	}
}
