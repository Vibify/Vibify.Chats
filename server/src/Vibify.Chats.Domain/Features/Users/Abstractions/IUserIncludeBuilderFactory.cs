using Vibify.Chats.Domain.Features.Users.Helpers;

namespace Vibify.Chats.Domain.Features.Users.Abstractions;

public interface IUserIncludeBuilderFactory
{
	public UserIncludeBuilder Create();
}
