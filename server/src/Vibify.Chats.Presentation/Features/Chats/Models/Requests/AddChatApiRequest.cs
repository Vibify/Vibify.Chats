using Vibify.Chats.Presentation.Features.Chats.Models.Bodies;

namespace Vibify.Chats.Presentation.Features.Chats.Models.Requests;

public record AddChatApiRequest(
	[UserIdFromClaim] string ParticipantOneId,
	[FromBody] AddChatApiBody Body
);
