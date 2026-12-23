using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Utilities;

namespace Vibify.Chats.Application.Tests.Unit.Features.Chats.Utilities;

public abstract class BaseChatApplicationCommandUnitTest : BaseChatCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IChatCommandService Service { get; }

	protected BaseChatApplicationCommandUnitTest()
	{
		Mapper = MockFactory.CreateMapper(ChatsApplicationReference.Assembly);
		Service = ChatApplicationMockFactory.CreateCommandService();
	}
}
