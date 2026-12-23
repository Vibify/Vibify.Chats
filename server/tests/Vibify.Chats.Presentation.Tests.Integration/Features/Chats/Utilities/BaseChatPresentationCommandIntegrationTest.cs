using Vibify.Chats.Presentation.Features.Chats.Controllers.v1;
using Vibify.Chats.Tests.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Extensions;

namespace Vibify.Chats.Presentation.Tests.Integration.Features.Chats.Utilities;

public abstract class BaseChatPresentationCommandIntegrationTest : BaseChatWebCommandTest
{
	protected ChatCommandController Controller { get; }

	protected IChatEventClient EventClient { get; }

	protected IChatNotificationClient NotificationClient { get; }

	protected BaseChatPresentationCommandIntegrationTest(ChatsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetChatCommandController();
		EventClient = webApplicationFactory.CreateEventClient();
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
