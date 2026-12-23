using Vibify.Chats.Domain.Features.ChatMessageImages.Utilities;
using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.InvalidContentType;

namespace Vibify.Chats.Tests.Features.ChatMessages.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class ChatMessageImagesInvalidContentTypeWithMessageDataAttribute : InvalidContentTypeFormFileCollectionWithMessageDataAttribute
{
	public ChatMessageImagesInvalidContentTypeWithMessageDataAttribute()
		: base(ChatMessageImageConfigurations.ImageContentTypes)
	{
	}
}
