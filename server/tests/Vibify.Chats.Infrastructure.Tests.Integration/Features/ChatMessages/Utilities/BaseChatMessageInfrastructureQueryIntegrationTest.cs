using Vibify.Chats.Domain.Features.ChatMessages.Abstractions;

namespace Vibify.Chats.Infrastructure.Tests.Integration.Features.ChatMessages.Utilities;

public abstract class BaseChatMessageInfrastructureQueryIntegrationTest : BaseChatMessageWebQueryTest
{
	protected IChatMessageQueryRepository Repository { get; }

	protected BaseChatMessageInfrastructureQueryIntegrationTest(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Repository = ServiceScope.GetMessageQueryRepository();
	}
}
