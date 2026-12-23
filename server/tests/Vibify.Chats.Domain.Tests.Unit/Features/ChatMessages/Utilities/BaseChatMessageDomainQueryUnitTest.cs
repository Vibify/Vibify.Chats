using Vibify.Chats.Domain.Features.ChatMessages.Abstractions;
using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.ChatMessages.Utilities;

namespace Vibify.Chats.Domain.Tests.Unit.Features.ChatMessages.Utilities;

public abstract class BaseChatMessageDomainQueryUnitTest : BaseChatMessageQueryTest
{
	protected IChatQueryRepository Repository { get; }

	protected IChatMessageQueryRepository MessageRepository { get; }

	protected IChatMessageCollectionResponseFactory CollectionResponseFactory { get; }

	protected BaseChatMessageDomainQueryUnitTest()
	{
		Repository = ChatDomainMockFactory.CreateQueryRepository();
		MessageRepository = ChatMessageDomainMockFactory.CreateQueryRepository();
		CollectionResponseFactory = ChatMessageDomainMockFactory.CreateCollectionResponseFactory();
	}
}
