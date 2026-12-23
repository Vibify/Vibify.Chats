using Vibify.Chats.Presentation.Features.ChatMessages.Abstractions;

namespace Vibify.Chats.Presentation.Features.ChatMessages.Models.Requirements;

public record ChatMessageUpdateRequirement(string ParticipantTwoIdRouteKey, string MessageIdRouteKey) : IChatMessageOwnerRequirement;
