using Vibify.Chats.Domain.Features.ChatMessages.Abstractions;
using Vibify.Chats.Domain.Tests.Features.ChatMessages.Utilities;

namespace Vibify.Chats.Domain.Tests.Integration.Features.ChatMessages.Utilities;

public abstract class BaseChatMessageDomainQueryIntegrationTest : BaseChatMessageWebQueryTest
{
	protected IChatMessageQueryService Service { get; }

	protected BaseChatMessageDomainQueryIntegrationTest(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetChatMessageQueryService();
	}
}
