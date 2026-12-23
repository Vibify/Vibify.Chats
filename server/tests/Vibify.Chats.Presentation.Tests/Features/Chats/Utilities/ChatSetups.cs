using Vibify.Chats.Domain.Features.Chats.Models.Responses;
using Vibify.Chats.Domain.Features.Chats.Models.ValueObjects;
using Vibify.Chats.Presentation.Features.Chats.Controllers.v1;

namespace Vibify.Chats.Presentation.Tests.Features.Chats.Utilities;

public static class ChatSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public ChatCommandController GetChatCommandController()
		{
			return serviceProvider.GetRequiredService<ChatCommandController>();
		}

		public ChatQueryController GetChatQueryController()
		{
			return serviceProvider.GetRequiredService<ChatQueryController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public ChatCommandController GetChatCommandController()
		{
			return serviceScope.ServiceProvider.GetChatCommandController();
		}

		public ChatQueryController GetChatQueryController()
		{
			return serviceScope.ServiceProvider.GetChatQueryController();
		}

		internal async Task<Chat?> GetByIdAsync(
		ChatIdApiResponse id,
		CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				new ChatId(new(id.ParticipantOneId), new(id.ParticipantTwoId)),
				cancellationToken);
		}

		public async Task<Chat?> GetByIdAsync(
			AddChatApiResponse response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.Response,
				cancellationToken);
		}

		public async Task<Chat?> GetByIdAsync(
			ActionResult<AddChatApiResponse> response,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetByIdAsync(
				response.GetValue(),
				cancellationToken);
		}

		public async Task<ChatResponse?> GetCacheByIdAsync(
			GetCurrentChatByIdApiRequest request,
			CancellationToken cancellationToken)
		{
			return await serviceScope.GetCacheByIdAsync(new ChatId(new UserId(request.CurrentUserId), new UserId(request.ParticipantTwoId)), new UserId(request.CurrentUserId), cancellationToken);
		}
	}
}
