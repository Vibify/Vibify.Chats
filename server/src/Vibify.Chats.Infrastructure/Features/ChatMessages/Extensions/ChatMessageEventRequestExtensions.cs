using Vibify.Chats.Events.Features.ChatMessages.Models;
using Vibify.Common.Infrastructure.Features.Events.Utilities;

namespace Vibify.Chats.Infrastructure.Features.ChatMessages.Extensions;

public static class ChatMessageEventRequestExtensions
{
	extension(ChatMessageEventRequest chatMessage)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(chatMessage.ParticipantOneId, chatMessage.ParticipantTwoId, chatMessage.MessageId);
		}
	}
}
