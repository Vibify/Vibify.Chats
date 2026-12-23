using Vibify.Chats.Application.Features.Users.Abstractions;

namespace Vibify.Chats.Application.Features.Chats.Queries.GetById;

public record GetChatByIdQueryRequest(
	string ParticipantTwoId,
	string CurrentUserId)
	: IQueryRequest<GetChatByIdQueryResponse>, ICurrentUserableQueryRequest;
