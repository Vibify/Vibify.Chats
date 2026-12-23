using Vibify.Chats.Domain.Features.ChatMessageImages.Extensions;
using Vibify.Chats.Domain.Features.ChatMessages.Extensions;
using Vibify.Chats.Domain.Features.Chats.Extensions;
using Vibify.Chats.Domain.Features.Users.Extensions;
using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Chats.Domain.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddDomain()
		{
			serviceCollection
				.AddUserServices()
				.AddChatServices()
				.AddChatMessageServices()
				.AddChatMessageImageServices();

			serviceCollection
				.AddMappers(ChatsDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddValidations(ChatsDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddServicesWithMatchingInterfaces(ChatsDomainReference.Assembly);

			return serviceCollection;
		}
	}
}
