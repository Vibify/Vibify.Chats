using Vibify.Chats.Presentation.Tests.Features.Chats.Abstractions;
using Vibify.Chats.Presentation.Tests.Features.Chats.Helpers;
using Vibify.Chats.Tests.Features.Common.Utilities;
using Vibify.Common.Presentation.Tests.Features.Helpers;

namespace Vibify.Chats.Presentation.Tests.Features.Chats.Extensions;

public static class ChatsWebApplicationFactoryExtensions
{
	extension(ChatsWebApplicationFactory webApplicationFactory)
	{
		public IChatApiClient CreateApiClient()
		{
			return new ChatApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
