namespace Vibify.Chats.Events.Features.ChatMessages.Models;

public record ChatMessageUpdatedEventRequest(ChatMessageEventRequest ChatMessage) : IEventRequest;
