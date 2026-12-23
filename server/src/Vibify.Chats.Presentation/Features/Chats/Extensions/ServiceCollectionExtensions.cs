using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Presentation.Features.Chats.Helpers;

namespace Vibify.Chats.Presentation.Features.Chats.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddChatServices()
		{
			serviceCollection.AddScoped<IChatNotificationService, ChatNotificationService>();

			return serviceCollection;
		}
	}
}
