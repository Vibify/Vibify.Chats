using Vibify.Chats.Domain.Features.Chats.Helpers;
using Vibify.Common.Infrastructure.Features.Databases.Helpers;

namespace Vibify.Chats.Domain.Tests.Features.Chats.Utilities;

public static class ChatDomainMockFactory
{
	public static IChatFactory CreateFactory()
	{
		return Mocker.Mock<IChatFactory>();
	}

	public static IChatCollectionResponseFactory CreateCollectionResponseFactory()
	{
		return new ChatCollectionResponseFactory(new Paginator());
	}

	public static IChatCommandRepository CreateCommandRepository()
	{
		return Mocker.Mock<IChatCommandRepository>();
	}

	public static IChatQueryRepository CreateQueryRepository()
	{
		return Mocker.Mock<IChatQueryRepository>();
	}

	public static IChatNotificationService CreateNotificationService()
	{
		return Mocker.Mock<IChatNotificationService>();
	}
}
