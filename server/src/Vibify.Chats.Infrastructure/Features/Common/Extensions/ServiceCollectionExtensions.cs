using Vibify.Chats.Infrastructure.Features.ChatMessageImages.Extensions;
using Vibify.Chats.Infrastructure.Features.Chats.Extensions;
using Vibify.Chats.Infrastructure.Features.Common.Utilities;
using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Infrastructure.Features.AccessTokens.Extensions;
using Vibify.Common.Infrastructure.Features.Caches.Extensions;
using Vibify.Common.Infrastructure.Features.Common.Extensions;
using Vibify.Common.Infrastructure.Features.DateTimes.Extensions;
using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Common.Infrastructure.Features.Guids.Extensions;
using Vibify.Common.Infrastructure.Features.Hubs.Extensions;
using Vibify.Common.Infrastructure.Features.Images.Extensions;
using Vibify.Common.Infrastructure.Features.Jsons.Extensions;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Extensions;
using Vibify.Common.Infrastructure.Features.Summarizers.Extensions;
using Vibify.Common.Infrastructure.Features.Telemetries.Extensions;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace Vibify.Chats.Infrastructure.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddInfrastructure(
			IConfiguration configuration,
			IWebHostEnvironment webHostEnvironment)
		{
			serviceCollection.AddServicesWithMatchingInterfaces(ChatsInfrastructureReference.Assembly);

			serviceCollection
				.AddUserServices()
				.AddChatServices()
				.AddChatMessageServices()
				.AddChatMessageImageServices();

			serviceCollection
				.AddTelemetries(configuration, webHostEnvironment)
				.AddMappers(ChatsInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddValidations(ChatsInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddDatabases(configuration, ChatsInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddEvents(configuration, riderConfigurator => riderConfigurator.MapChatEventProducer().MapChatMessageEventProducer(), (context, kafkaConfigurator) => kafkaConfigurator.MapUserEventHandler(context, ChatsEventHandlerUtilities.Prefix), ChatsInfrastructureReference.Assembly)
				.AddOutboxEvents()
				.AddAccessTokens(configuration)
				.AddCaches(configuration)
				.AddHubs(configuration)
				.AddImages(configuration)
				.AddSummarizers(configuration)
				.AddJsons()
				.AddGuids()
				.AddDateTimes();

			return serviceCollection;
		}
	}
}
