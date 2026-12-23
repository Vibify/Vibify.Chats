using Vibify.Chats.Presentation.Features.ChatMessages.Utilities;
using Vibify.Chats.Tests.Features.ChatMessages.Abstractions;
using Vibify.Chats.Tests.Features.ChatMessages.Helpers;
using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;

namespace Vibify.Chats.Tests.Features.ChatMessages.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatMessageEventClient CreateMessageEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new ChatMessageEventClient(eventClient);
		}

		public IChatMessageNotificationClient CreateMessageNotificationClient(UserId participantTwoId)
		{
			var connection = webApplicationFactory.CreateHubConnection(participantTwoId.Id, ChatMessageRoutes.Hub);

			return new ChatMessageNotificationClient(new NotificationClient(connection));
		}
	}
}
