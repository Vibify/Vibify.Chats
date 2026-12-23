namespace Vibify.Chats.Domain.Features.Chats.Models.ValueObjects;

public record ChatId(UserId ParticipantOneId, UserId ParticipantTwoId) : IEntityId;
