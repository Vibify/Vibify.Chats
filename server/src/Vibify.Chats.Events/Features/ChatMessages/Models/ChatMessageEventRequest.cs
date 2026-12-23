using Vibify.Chats.Events.Features.ChatMessageImages.Models;
using Vibify.Chats.Events.Features.Chats.Models;

namespace Vibify.Chats.Events.Features.ChatMessages.Models;

public record ChatMessageEventRequest(
	string ParticipantOneId,
	string ParticipantTwoId,
	string MessageId,
	UserEventRequest Sender,
	ChatEventRequest Chat,
	ICollection<ChatMessageImageEventRequest> ChatMessageImages,
	string Content,
	string Summary,
	DateTimeOffset CreatedAtUtc,
	DateTimeOffset UpdatedAtUtc);
