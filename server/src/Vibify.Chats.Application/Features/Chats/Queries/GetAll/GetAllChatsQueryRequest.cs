using Vibify.Chats.Application.Features.Users.Abstractions;

namespace Vibify.Chats.Application.Features.Chats.Queries.GetAll;

public record GetAllChatsQueryRequest(
	string ParticipantTwoName,
	string CurrentUserId,
	CommonSortOrder SortOrder,
	ChatsSortTerm SortTerm,
	int Page,
	int PageSize)
	: IQueryRequest<GetAllChatsQueryResponse>, ISortableQueryRequest<ChatsSortTerm>, IPaginatableQueryRequest, ICurrentUserableQueryRequest;
