using Vibify.Chats.Presentation.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Abstractions;
using Vibify.Common.Tests.Features.Abstractions;

namespace Vibify.Chats.Tests.Features.Chats.Helpers;

public class ChatNotificationClient : IChatNotificationClient
{
	private readonly INotificationClient _notificationClient;

	public ChatNotificationClient(INotificationClient notificationClient)
	{
		_notificationClient = notificationClient;
		_notificationClient
			.On<ChatAddedNotificationRequest>(nameof(IChatHubClient.Added));
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StartAsync(cancellationToken);
	}

	public async Task StopAsync(CancellationToken cancellationToken)
	{
		await _notificationClient.StopAsync(cancellationToken);
	}

	public async Task<ChatAddedNotificationRequest> PublishedAddedAsync(CancellationToken cancellationToken)
	{
		return await _notificationClient.PublishedAsync<ChatAddedNotificationRequest>(cancellationToken);
	}
}
