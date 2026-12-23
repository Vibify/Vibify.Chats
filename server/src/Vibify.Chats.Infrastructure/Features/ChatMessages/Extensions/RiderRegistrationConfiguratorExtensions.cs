using MassTransit;

using Vibify.Chats.Events.Features.ChatMessages.Models;
using Vibify.Common.Infrastructure.Features.Events.Extensions;

namespace Vibify.Chats.Infrastructure.Features.ChatMessages.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapChatMessageEventProducer()
		{
			riderConfigurator
				.MapEventProducer<ChatMessageAddedEventRequest>(message => message.ChatMessage.GetKey())
				.MapEventProducer<ChatMessageUpdatedEventRequest>(message => message.ChatMessage.GetKey())
				.MapEventProducer<ChatMessageDeletedEventRequest>(message => message.ChatMessage.GetKey());

			return riderConfigurator;
		}
	}
}
