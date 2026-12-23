using Vibify.Chats.Infrastructure.Tests.Features.Users.Abstractions;
using Vibify.Chats.Infrastructure.Tests.Features.Users.Helpers;
using Vibify.Chats.Tests.Features.Common.Utilities;

namespace Vibify.Chats.Infrastructure.Tests.Features.Users.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IUserEventClient CreateUserEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new UserEventClient(eventClient);
		}
	}
}
