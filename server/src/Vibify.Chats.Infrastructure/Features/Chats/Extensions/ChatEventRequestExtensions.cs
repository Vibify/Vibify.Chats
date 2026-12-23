using Vibify.Chats.Events.Features.Chats.Models;
using Vibify.Common.Infrastructure.Features.Events.Utilities;

namespace Vibify.Chats.Infrastructure.Features.Chats.Extensions;

public static class ChatEventRequestExtensions
{
	extension(ChatEventRequest chat)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(chat.ParticipantOneId, chat.ParticipantTwoId);
		}
	}
}
