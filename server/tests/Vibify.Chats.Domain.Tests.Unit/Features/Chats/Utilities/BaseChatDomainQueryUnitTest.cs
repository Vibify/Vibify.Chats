using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Domain.Features.Users.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Utilities;

namespace Vibify.Chats.Domain.Tests.Unit.Features.Chats.Utilities;

public abstract class BaseChatDomainQueryUnitTest : BaseChatQueryTest
{
	protected IChatQueryRepository Repository { get; }

	protected IUserQueryRepository UserRepository { get; }

	internal IChatCollectionResponseFactory CollectionResponseFactory { get; }

	protected BaseChatDomainQueryUnitTest()
	{
		Repository = ChatDomainMockFactory.CreateQueryRepository();
		UserRepository = UserDomainMockFactory.CreateQueryRepository();
		CollectionResponseFactory = ChatDomainMockFactory.CreateCollectionResponseFactory();
	}
}
