using Vibify.Chats.Presentation.Tests.Features.ChatMessages.Abstractions;
using Vibify.Chats.Presentation.Tests.Features.ChatMessages.Helpers;
using Vibify.Chats.Tests.Features.Common.Utilities;
using Vibify.Common.Presentation.Tests.Features.Helpers;

namespace Vibify.Chats.Presentation.Tests.Features.ChatMessages.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatMessageApiClient CreateMessageApiClient()
		{
			return new ChatMessageApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
