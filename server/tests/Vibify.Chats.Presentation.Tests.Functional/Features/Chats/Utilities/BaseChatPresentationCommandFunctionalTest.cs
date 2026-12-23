using Vibify.Chats.Presentation.Tests.Features.Chats.Abstractions;
using Vibify.Chats.Presentation.Tests.Features.Chats.Extensions;
using Vibify.Chats.Tests.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Extensions;
using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;

namespace Vibify.Chats.Presentation.Tests.Functional.Features.Chats.Utilities;

public abstract class BaseChatPresentationCommandFunctionalTest : BaseChatWebCommandTest
{
	protected IChatApiClient ApiClient { get; }

	protected IChatEventClient EventClient { get; }

	protected IChatNotificationClient NotificationClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseChatPresentationCommandFunctionalTest(ChatsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ApiClient = webApplicationFactory.CreateApiClient();
		EventClient = webApplicationFactory.CreateEventClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
		NotificationClient = webApplicationFactory.CreateNotificationClient(ParticipantTwoId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await EventClient.StartAsync(CancellationToken);
		await NotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await EventClient.StopAsync(CancellationToken);
		await NotificationClient.StopAsync(CancellationToken);
	}
}

