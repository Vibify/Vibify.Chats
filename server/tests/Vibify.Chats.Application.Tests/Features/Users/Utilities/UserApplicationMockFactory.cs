using Vibify.Chats.Domain.Features.Users.Abstractions;

namespace Vibify.Chats.Application.Tests.Features.Users.Utilities;

public static class UserApplicationMockFactory
{
	public static IUserCommandService CreateCommandService()
	{
		return Mocker.Mock<IUserCommandService>();
	}
}
