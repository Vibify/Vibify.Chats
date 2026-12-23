using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Domain.Features.Common.Extensions;
using Vibify.Chats.Domain.Features.Users.Abstractions;
using Vibify.Chats.Tests.Features.Chats.Utilities;
using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;

namespace Vibify.Chats.Domain.Tests.Unit.Features.Chats.Utilities;

public abstract class BaseChatDomainCommandUnitTest : BaseChatCommandTest
{
	protected IChatFactory Factory { get; }

	protected IApplicationMapper Mapper { get; }

	protected IEventPublisher EventPublisher { get; }

	protected IChatCommandRepository Repository { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IUserCommandRepository UserRepository { get; }

	protected IChatNotificationService NotificationService { get; }

	protected BaseChatDomainCommandUnitTest()
	{
		Factory = ChatDomainMockFactory.CreateFactory();
		Mapper = MockFactory.CreateMapper(ChatsDomainReference.Assembly);
		EventPublisher = DomainMockFactory.CreateEventPublisher();
		Repository = ChatDomainMockFactory.CreateCommandRepository();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		UserRepository = UserDomainMockFactory.CreateCommandRepository();
		NotificationService = ChatDomainMockFactory.CreateNotificationService();
	}
}
