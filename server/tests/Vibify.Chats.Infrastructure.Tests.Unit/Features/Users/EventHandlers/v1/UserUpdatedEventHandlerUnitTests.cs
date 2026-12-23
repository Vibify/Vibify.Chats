using Vibify.Chats.Infrastructure.Features.Users.EventHandlers;
using Vibify.Chats.Infrastructure.Tests.Features.Users.Builders;
using Vibify.Common.Infrastructure.Tests.Features.Utilities;
using Vibify.Identity.Events.Features.Users;

namespace Vibify.Chats.Infrastructure.Tests.Unit.Features.Users.EventHandlers.v1;

public class UserUpdatedEventHandlerUnitTests : BaseUserInfrastructureEventHandlerUnitTest
{
	private readonly UserUpdatedEventRequestBuilderFactory _requestBuilderFactory;
	private readonly UserUpdatedEventRequestBuilder _requestBuilder;
	private readonly UserUpdatedEventRequest _request;

	private readonly UserUpdatedEventHandler _handler;

	public UserUpdatedEventHandlerUnitTests()
	{
		_requestBuilderFactory = new();
		_requestBuilder = _requestBuilderFactory.Create(ParticipantOne);
		_request = _requestBuilder.Build();

		_handler = new(Mapper, Sender);
	}

	[Fact]
	public async Task Consume_ShouldCallTheSenderSendAsync_WhenRequestIsValid()
	{
		// Act
		await _handler.Consume(_request, CancellationToken);

		// Assert
		await Sender.ShouldHaveReceivedOneSendAsync(_request, CancellationToken);
	}
}
