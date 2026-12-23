using Vibify.Chats.Domain.Features.Users.Abstractions;
using Vibify.Chats.Domain.Features.Users.Helpers;

namespace Vibify.Chats.Tests.Features.Users.Utilities;

public static class UserMockFactory
{
	public static IUserIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new UserIncludeBuilderFactory(new UserIncludeDescriptorFactory());
	}
}
