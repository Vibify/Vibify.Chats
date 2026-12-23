using Vibify.Chats.Presentation.Features.Users.Abstractions;

namespace Vibify.Chats.Presentation.Features.Chats.Models.Requests;

public record GetCurrentChatByIdApiRequest(
	[FromRoute] string ParticipantTwoId,
	[UserIdFromClaim] string CurrentUserId) : ICurrentUserableApiRequest;
