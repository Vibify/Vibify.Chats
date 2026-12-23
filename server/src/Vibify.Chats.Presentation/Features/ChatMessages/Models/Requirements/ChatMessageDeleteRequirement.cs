using Vibify.Chats.Presentation.Features.ChatMessages.Abstractions;

namespace Vibify.Chats.Presentation.Features.ChatMessages.Models.Requirements;

public record ChatMessageDeleteRequirement(string ParticipantTwoIdRouteKey, string MessageIdRouteKey) : IChatMessageOwnerRequirement;
