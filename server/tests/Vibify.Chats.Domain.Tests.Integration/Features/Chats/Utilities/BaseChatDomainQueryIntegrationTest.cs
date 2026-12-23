using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Domain.Tests.Features.Chats.Utilities;

namespace Vibify.Chats.Domain.Tests.Integration.Features.Chats.Utilities;

public abstract class BaseChatDomainQueryIntegrationTest : BaseChatWebQueryTest
{
	protected IChatQueryService Service { get; }

	protected BaseChatDomainQueryIntegrationTest(ChatsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetChatQueryService();
	}
}
