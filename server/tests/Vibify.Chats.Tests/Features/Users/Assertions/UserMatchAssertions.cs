using Vibify.Chats.Tests.Features.ChatMessages.Assertions;
using Vibify.Chats.Tests.Features.Users.Assertions;

namespace Vibify.Chats.Tests.Features.Users.Assertions;

public static class UserMatchAssertions
{
	extension(User u)
	{
		public void ShouldSatisfy(User user)
		{
			u.ShouldSatisfy(u => u.Matches(user));
		}
	}
}
