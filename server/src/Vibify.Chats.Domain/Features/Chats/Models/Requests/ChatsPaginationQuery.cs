namespace Vibify.Chats.Domain.Features.Chats.Models.Requests;

public record ChatsPaginationQuery(
	int Page,
	int PageSize) : IPaginationQuery;
