using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Domain.Features.Chats.Models.Requests;
using Vibify.Chats.Presentation.Features.Chats.Abstractions;

using Microsoft.AspNetCore.SignalR;

namespace Vibify.Chats.Presentation.Features.Chats.Helpers;

internal class ChatNotificationService : IChatNotificationService
{
	private readonly IHubContext<ChatHub, IChatHubClient> _hubContext;

	public ChatNotificationService(IHubContext<ChatHub, IChatHubClient> hubContext)
	{
		_hubContext = hubContext;
	}

	public async Task AddedAsync(ChatAddedNotificationRequest request, CancellationToken cancellationToken)
	{
		await _hubContext.Clients.Users([request.Chat.ParticipantOneId, request.Chat.ParticipantTwoId]).Added(request);
	}
}
