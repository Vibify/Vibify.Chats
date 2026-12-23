using Vibify.Chats.Presentation.Features.Chats.Controllers.v1;

namespace Vibify.Chats.Presentation.Tests.Integration.Features.Chats.Utilities;

public abstract class BaseChatPresentationQueryIntegrationTest : BaseChatWebQueryTest
{
	protected ChatQueryController Controller { get; }

	protected BaseChatPresentationQueryIntegrationTest(ChatsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetChatQueryController();
	}
}
