using Vibify.Chats.Domain.Features.ChatMessages.Abstractions;
using Vibify.Chats.Presentation.Features.ChatMessages.Helpers;
using Vibify.Chats.Presentation.Features.ChatMessages.Helpers.Authorizations;
using Vibify.Chats.Presentation.Features.ChatMessages.Models.Requests;
using Vibify.Chats.Presentation.Features.ChatMessages.Models.Requirements;
using Vibify.Chats.Presentation.Features.ChatMessages.Utilities;
using Vibify.Common.Presentation.Features.Authorizations.Extensions;

namespace Vibify.Chats.Presentation.Features.ChatMessages.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddChatMessageServices()
		{
			serviceCollection.AddScoped<IChatMessageNotificationService, ChatMessageNotificationService>();
			serviceCollection.AddAuthorizationHandler<ChatMessageOwnerAuthorizationHandler>();
			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(ChatMessageAuthorizationPolicies.Update, new ChatMessageUpdateRequirement(nameof(UpdateChatMessageApiRequest.ParticipantTwoId), nameof(UpdateChatMessageApiRequest.MessageId)))
				.AddRequirementPolicy(ChatMessageAuthorizationPolicies.Delete, new ChatMessageDeleteRequirement(nameof(DeleteCurrentChatMessageApiRequest.ParticipantTwoId), nameof(DeleteCurrentChatMessageApiRequest.MessageId)));

			return serviceCollection;
		}
	}
}
