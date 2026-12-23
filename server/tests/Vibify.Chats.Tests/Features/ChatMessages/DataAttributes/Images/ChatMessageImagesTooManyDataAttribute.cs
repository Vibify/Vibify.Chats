using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.TooMany;

namespace Vibify.Chats.Tests.Features.ChatMessages.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class ChatMessageImagesTooManyDataAttribute : TooManyFormFileCollectionDataAttribute
{
	public ChatMessageImagesTooManyDataAttribute()
		: base(ChatMessageConfigurations.ImagesMaxCount)
	{
	}
}
