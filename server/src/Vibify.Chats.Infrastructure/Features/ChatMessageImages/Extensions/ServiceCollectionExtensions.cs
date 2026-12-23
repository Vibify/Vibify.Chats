using Vibify.Chats.Domain.Features.ChatMessageImages.Abstractions;
using Vibify.Chats.Infrastructure.Features.ChatMessageImages.Helpers.Repositories;

namespace Vibify.Chats.Infrastructure.Features.ChatMessageImages.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddChatMessageImageServices()
		{
			const string CollectionName = "chat_message_images";

			serviceCollection.AddCollection<ChatMessageImage, ChatMessageImageId>(CollectionName);

			serviceCollection.Decorate<IChatMessageImageCommandRepository, ChatMessageImageCacheCommandRepository>();

			BsonClassMap.TryRegisterClassMap<ChatMessageImage>(cm =>
			{
				cm.MapIdMember(c => c.Id);

				cm.MapMember(c => c.Id);
				cm.MapMember(c => c.Url);
				cm.MapDateTimeMember(c => c.CreatedAtUtc);

				cm.MapMemberWithoutSerialization(c => c.ChatMessage);

				cm.MapCreator(c => new ChatMessageImage(
					c.Id,
					c.Url,
					c.CreatedAtUtc));

				cm.IgnoreExtraElements();
			});

			return serviceCollection;
		}
	}
}
