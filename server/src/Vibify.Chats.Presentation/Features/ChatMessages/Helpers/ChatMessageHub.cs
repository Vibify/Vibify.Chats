using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using Vibify.Chats.Presentation.Features.ChatMessages.Abstractions;
using Vibify.Chats.Presentation.Features.ChatMessages.Models.Requests;

namespace Vibify.Chats.Presentation.Features.ChatMessages.Helpers;

[Authorize]
public class ChatMessageHub : Hub<IChatMessageHubClient>
{
	private readonly IApplicationMapper _mapper;

	public ChatMessageHub(IApplicationMapper mapper)
	{
		_mapper = mapper;
	}

	public async Task TypingStarted(TypingStartedHubRequest request)
	{
		await Clients.User(request.ParticipantTwoId).TypingStarted(_mapper.Map<TypingStartedNotificationRequest>(Context));
	}
}
