using Vibify.Chats.Presentation.Features.Chats.Helpers;
using Vibify.Chats.Presentation.Features.Chats.Utilities;

namespace Vibify.Chats.Presentation.Features.Chats.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapChatHub()
		{
			application.MapHub<ChatHub>(ChatRoutes.Hub);

			return application;
		}
	}
}
