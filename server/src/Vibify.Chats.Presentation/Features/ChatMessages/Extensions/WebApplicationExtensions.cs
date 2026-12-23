using Vibify.Chats.Presentation.Features.ChatMessages.Helpers;
using Vibify.Chats.Presentation.Features.ChatMessages.Utilities;

namespace Vibify.Chats.Presentation.Features.ChatMessages.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapChatMessageHub()
		{
			application.MapHub<ChatMessageHub>(ChatMessageRoutes.Hub);

			return application;
		}
	}
}
