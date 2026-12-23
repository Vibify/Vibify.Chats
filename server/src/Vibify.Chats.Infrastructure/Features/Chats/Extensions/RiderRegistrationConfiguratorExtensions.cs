using MassTransit;

using Vibify.Chats.Events.Features.Chats.Models;
using Vibify.Common.Infrastructure.Features.Events.Extensions;

namespace Vibify.Chats.Infrastructure.Features.Chats.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapChatEventProducer()
		{
			riderConfigurator
				.MapEventProducer<ChatAddedEventRequest>(message => message.Chat.GetKey());

			return riderConfigurator;
		}
	}
}
