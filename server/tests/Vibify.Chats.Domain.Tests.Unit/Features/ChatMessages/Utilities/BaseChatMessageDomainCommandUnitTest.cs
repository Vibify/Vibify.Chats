using Vibify.Chats.Domain.Features.ChatMessageImages.Abstractions;
using Vibify.Chats.Domain.Features.ChatMessages.Abstractions;
using Vibify.Chats.Domain.Features.Chats.Abstractions;
using Vibify.Chats.Domain.Features.Common.Extensions;
using Vibify.Chats.Domain.Tests.Features.ChatMessageImages.Utilities;
using Vibify.Chats.Tests.Features.ChatMessages.Utilities;
using Vibify.Chats.Tests.Features.Chats.Utilities;
using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Common.Domain.Features.Images.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;

namespace Vibify.Chats.Domain.Tests.Unit.Features.ChatMessages.Utilities;

public abstract class BaseChatMessageDomainCommandUnitTest : BaseChatMessageCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IGuidProvider GuidProvider { get; }

	protected IImageHandler ImageHandler { get; }

	protected IChatMessageFactory Factory { get; }

	protected IEventPublisher EventPublisher { get; }

	protected IChatCommandRepository Repository { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IChatMessageSummarizer MessageSummarizer { get; }

	protected IChatMessageImageFactory MessageImageFactory { get; }

	protected IChatMessageCommandRepository MessageRepository { get; }

	protected IChatIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected IChatMessageNotificationService NotificationService { get; }

	protected IChatMessageImageCommandRepository MessageImageRepository { get; }

	protected IChatMessageIncludeBuilderFactory MessageIncludeBuilderFactory { get; }

	protected BaseChatMessageDomainCommandUnitTest()
	{
		Mapper = MockFactory.CreateMapper(ChatsDomainReference.Assembly);
		GuidProvider = DomainMockFactory.CreateGuidProvider();
		ImageHandler = MockFactory.CreateImageHandler();
		Factory = ChatMessageDomainMockFactory.CreateFactory();
		EventPublisher = DomainMockFactory.CreateEventPublisher();
		Repository = ChatDomainMockFactory.CreateCommandRepository();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		MessageSummarizer = ChatMessageMockFactory.CreateSummarizer();
		MessageImageFactory = ChatMessageImageDomainMockFactory.CreateFactory();
		MessageRepository = ChatMessageDomainMockFactory.CreateCommandRepository();
		IncludeBuilderFactory = ChatMockFactory.CreateIncludeBuilderFactory();
		NotificationService = ChatMessageDomainMockFactory.CreateNotificationService();
		MessageImageRepository = ChatMessageImageDomainMockFactory.CreateCommandRepository();
		MessageIncludeBuilderFactory = ChatMessageMockFactory.CreateIncludeBuilderFactory();
	}
}
