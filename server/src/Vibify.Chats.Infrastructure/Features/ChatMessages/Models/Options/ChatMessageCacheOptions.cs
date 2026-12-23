using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Chats.Infrastructure.Features.ChatMessages.Models.Options;

public record ChatMessageCacheOptions(
	IDictionary<string, TimeSpan> Expirations) : IApplicationOptions
{
	public const string SectionName = "ChatMessageCacheConfiguration";
}
