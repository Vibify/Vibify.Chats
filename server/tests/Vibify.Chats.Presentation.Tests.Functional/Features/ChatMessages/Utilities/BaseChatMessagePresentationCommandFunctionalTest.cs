using Vibify.Chats.Presentation.Tests.Features.ChatMessages.Abstractions;
using Vibify.Chats.Presentation.Tests.Features.ChatMessages.Extensions;
using Vibify.Chats.Tests.Features.ChatMessages.Abstractions;
using Vibify.Chats.Tests.Features.ChatMessages.Extensions;
using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;

namespace Vibify.Chats.Presentation.Tests.Functional.Features.ChatMessages.Utilities;

public abstract class BaseChatMessagePresentationCommandFunctionalTest : BaseChatMessageWebCommandTest
{
	protected IChatMessageApiClient ApiClient { get; }

	protected IChatMessageEventClient MessageEventClient { get; }

	protected IChatMessageNotificationClient MessageNotificationClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseChatMessagePresentationCommandFunctionalTest(ChatsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ApiClient = webApplicationFactory.CreateMessageApiClient();
		MessageEventClient = webApplicationFactory.CreateMessageEventClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
		MessageNotificationClient = webApplicationFactory.CreateMessageNotificationClient(ParticipantTwoId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await MessageEventClient.StartAsync(CancellationToken);
		await MessageNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await MessageEventClient.StopAsync(CancellationToken);
		await MessageNotificationClient.StopAsync(CancellationToken);
	}
}
