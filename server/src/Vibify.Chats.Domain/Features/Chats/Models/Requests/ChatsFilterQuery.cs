namespace Vibify.Chats.Domain.Features.Chats.Models.Requests;

public record ChatsFilterQuery(
	UserId ParticipantOneId,
	Name ParticipantTwoName);
