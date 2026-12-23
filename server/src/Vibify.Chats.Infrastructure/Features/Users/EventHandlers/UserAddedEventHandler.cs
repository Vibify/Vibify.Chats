using Vibify.Chats.Application.Features.Users.Commands.Add;
using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Infrastructure.Features.Events.Abstractions;
using Vibify.Identity.Events.Features.Users;

using MassTransit;

namespace Vibify.Chats.Infrastructure.Features.Users.EventHandlers;

public class UserAddedEventHandler : IEventHandler<UserAddedEventRequest>
{
	private readonly IApplicationMapper _mapper;
	private readonly IApplicationSender _sender;

	public UserAddedEventHandler(
		IApplicationMapper mapper,
		IApplicationSender sender)
	{
		_mapper = mapper;
		_sender = sender;
	}

	public async Task Consume(ConsumeContext<UserAddedEventRequest> context)
	{
		var request = _mapper.Map<AddUserCommandRequest>(context.Message);
		await _sender.SendAsync(request, context.CancellationToken);
	}
}
