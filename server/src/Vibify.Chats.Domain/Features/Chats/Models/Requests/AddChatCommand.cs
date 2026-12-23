namespace Vibify.Chats.Domain.Features.Chats.Models.Requests;

public record AddChatCommand(UserId ParticipantOneId, UserId ParticipantTwoId);
