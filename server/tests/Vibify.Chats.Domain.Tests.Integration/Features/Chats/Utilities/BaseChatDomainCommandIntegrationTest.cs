using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Domain.Tests.Features.Chats.Utilities;
using Vibify.Chats.Tests.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Extensions;

namespace Vibify.Chats.Domain.Tests.Integration.Features.Chats.Utilities;

public abstract class BaseChatDomainCommandIntegrationTest : BaseChatWebCommandTest
{
	protected IChatCommandService Service { get; }

	protected IChatEventClient EventClient { get; }

	protected IChatNotificationClient NotificationClient { get; }

	protected BaseChatDomainCommandIntegrationTest(ChatsWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Service = ServiceScope.GetChatCommandService();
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
