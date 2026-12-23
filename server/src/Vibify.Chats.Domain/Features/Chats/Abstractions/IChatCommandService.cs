namespace Vibify.Chats.Domain.Features.Chats.Abstractions;

public interface IChatCommandService
{
	public Task<ChatId> AddAsync(AddChatCommand command, CancellationToken cancellationToken);
}
