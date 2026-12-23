using Vibify.Chats.Presentation.Features.ChatMessages.Extensions;
using Vibify.Chats.Presentation.Features.Chats.Extensions;
using Vibify.Chats.Presentation.Features.Users.Extensions;
using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Presentation.Features.Common.Extensions;
using Vibify.Common.Presentation.Features.Common.Models;
using Vibify.Common.Presentation.Features.Controllers.Extensions;
using Vibify.Common.Presentation.Features.Exceptions.Extensions;

namespace Vibify.Chats.Presentation.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddPresentation(IConfiguration configuration)
		{
			serviceCollection
				.AddUserServices()
				.AddChatServices()
				.AddChatMessageServices();

			serviceCollection
				.AddValidatedOptions<MainOptions>(MainOptions.SectionName)
				.AddServicesWithMatchingInterfaces(ChatsPresentationReference.Assembly)
				.AddApiControllers()
				.AddMappers(ChatsPresentationReference.Assembly, CommonPresentationReference.Assembly)
				.AddValidations(ChatsPresentationReference.Assembly, CommonPresentationReference.Assembly)
				.AddAuthorizationPolicies()
				.AddCorsPolicies(configuration)
				.AddRateLimiterPolicies(configuration)
				.AddExceptions();

			return serviceCollection;
		}
	}
}
