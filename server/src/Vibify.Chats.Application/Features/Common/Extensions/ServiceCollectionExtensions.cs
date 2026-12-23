using Vibify.Chats.Application.Features.Chats.Extensions;
using Vibify.Common.Application.Features.Common.Extensions;
using Vibify.Common.Application.Features.Requests.Extensions;
using Vibify.Common.Domain.Features.Mappers.Extensions;

namespace Vibify.Chats.Application.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddApplication()
		{
			serviceCollection
				.AddUserServices()
				.AddChatServices()
				.AddChatMessageServices();

			serviceCollection
				.AddRequests(ChatsApplicationReference.Assembly)
				.AddMappers(ChatsApplicationReference.Assembly, CommonApplicationReference.Assembly)
				.AddValidations(ChatsApplicationReference.Assembly);

			return serviceCollection;
		}
	}
}
