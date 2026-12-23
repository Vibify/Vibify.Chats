using Vibify.Chats.Domain.Features.Chats.Models.Responses;

namespace Vibify.Chats.Infrastructure.Tests.Features.Chats.Utilities;

public static class ChatMapper
{
	extension(ICollection<Chat> chats)
	{
		public ICollection<ChatResponse> ToResponse(
			ChatsFilterQuery filterQuery,
			ChatsPaginationQuery paginationQuery)
		{
			return chats.Filter(paginationQuery, chat => chat.MatchesFilter(filterQuery), chat => chat.ToResponseWithoutParticipantOne());
		}

		public long ToTotalCountResponse(
			ChatsFilterQuery filterQuery)
		{
			return chats.Count(chat => chat.MatchesFilter(filterQuery));
		}
	}
}
