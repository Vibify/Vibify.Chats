using Vibify.Chats.Domain.Features.Users.Helpers;

namespace Vibify.Chats.Domain.Features.Users.Abstractions;

public interface ISenderIncludeBuilderFactory
{
	public SenderIncludeBuilder Create();
}
