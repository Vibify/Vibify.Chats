using Vibify.Chats.Presentation.Features.Chats.Utilities;
using Vibify.Chats.Tests.Features.Chats.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Helpers;
using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;

namespace Vibify.Chats.Tests.Features.Chats.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatEventClient CreateEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new ChatEventClient(eventClient);
		}

		public IChatNotificationClient CreateNotificationClient(UserId participantTwoId)
		{
			var connection = webApplicationFactory.CreateHubConnection(participantTwoId.Id, ChatRoutes.Hub);

			return new ChatNotificationClient(new NotificationClient(connection));
		}
	}
}
