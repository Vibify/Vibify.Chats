using Vibify.Chats.Application.Features.Users.Abstractions;

namespace Vibify.Chats.Application.Features.ChatMessages.Queries.GetById;

public record GetChatMessageByIdQueryRequest(
	string ParticipantTwoId,
	string MessageId,
	string CurrentUserId) : IQueryRequest<GetChatMessageByIdQueryResponse>, ICurrentUserableQueryRequest;
