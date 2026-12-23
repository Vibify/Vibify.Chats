using Vibify.Common.Tests.Features.DataAttributes.FormFileCollections.InvalidContentType;

namespace Vibify.Chats.Tests.Features.ChatMessages.DataAttributes.Images;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class ChatMessageImagesInvalidContentTypeDataAttribute : InvalidContentTypeFormFileCollectionDataAttribute
{
}
