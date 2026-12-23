using Vibify.Chats.Infrastructure.Features.Common.Extensions;
using Vibify.Chats.Tests.Features.Users.Utilities;
using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;

namespace Vibify.Chats.Infrastructure.Tests.Unit.Features.Users.Utilities;

public abstract class BaseUserInfrastructureEventHandlerUnitTest : BaseUserCommandTest
{
	protected IApplicationSender Sender { get; }

	protected IApplicationMapper Mapper { get; }

	protected BaseUserInfrastructureEventHandlerUnitTest()
	{
		Sender = MockFactory.CreateApplicationSender();
		Mapper = MockFactory.CreateMapper(ChatsInfrastructureReference.Assembly);
	}
}
