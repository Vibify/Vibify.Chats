using Vibify.Chats.Presentation.Features.Common.Extensions;
using Vibify.Chats.Tests.Features.ChatMessages.Utilities;

namespace Vibify.Chats.Presentation.Tests.Unit.Features.ChatMessages.Utilities;

public abstract class BaseChatMessagePresentationQueryUnitTest : BaseChatMessageQueryTest
{
	protected IApplicationSender Sender { get; }

	protected IApplicationMapper Mapper { get; }

	protected BaseChatMessagePresentationQueryUnitTest()
	{
		Sender = MockFactory.CreateApplicationSender();
		Mapper = MockFactory.CreateMapper(ChatsPresentationReference.Assembly);
	}
}
