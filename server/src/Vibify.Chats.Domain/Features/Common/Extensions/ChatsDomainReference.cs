using System.Reflection;

namespace Vibify.Chats.Domain.Features.Common.Extensions;

public static class ChatsDomainReference
{
	public static readonly Assembly Assembly = typeof(ChatsDomainReference).Assembly;
}
