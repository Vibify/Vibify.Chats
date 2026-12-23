using Vibify.Chats.Domain.Features.ChatMessageImages.Abstractions;
using Vibify.Chats.Domain.Tests.Features.ChatMessageImages.Utilities;
using Vibify.Chats.Tests.Features.ChatMessageImages.Utilities;
using Vibify.Common.Domain.Features.Guids.Abstractions;

namespace Vibify.Chats.Domain.Tests.Unit.Features.ChatMessageImages.Utilities;

public abstract class BaseChatMessageImageDomainCommandUnitTest : BaseChatMessageImageCommandTest
{
	protected IGuidProvider GuidProvider { get; }

	protected IChatMessageImageFactory Factory { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IChatMessageImageCommandRepository Repository { get; }

	protected BaseChatMessageImageDomainCommandUnitTest()
	{
		GuidProvider = DomainMockFactory.CreateGuidProvider();
		Factory = ChatMessageImageDomainMockFactory.CreateFactory();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		Repository = ChatMessageImageDomainMockFactory.CreateCommandRepository();
	}
}
