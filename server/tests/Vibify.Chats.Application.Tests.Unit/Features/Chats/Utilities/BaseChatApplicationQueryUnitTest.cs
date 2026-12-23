using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Utilities;

namespace Vibify.Chats.Application.Tests.Unit.Features.Chats.Utilities;

public abstract class BaseChatApplicationQueryUnitTest : BaseChatQueryTest
{
	protected IApplicationMapper Mapper { get; }

	protected IChatQueryService Service { get; }

	protected BaseChatApplicationQueryUnitTest()
	{
		Mapper = MockFactory.CreateMapper(ChatsApplicationReference.Assembly);
		Service = ChatApplicationMockFactory.CreateQueryService();
	}
}
