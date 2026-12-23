using Vibify.Chats.Domain.Features.Chats.Models.Requests;
using Vibify.Chats.Presentation.Features.Chats.Utilities;
using Vibify.Chats.Presentation.Features.Users.Abstractions;
using Vibify.Chats.Presentation.Features.Users.Utilities;

namespace Vibify.Chats.Presentation.Features.Chats.Models.Requests;

public record GetAllCurrentChatsApiRequest(
	[UserIdFromClaim] string CurrentUserId,
	[FromQuery] string ParticipantTwoName = UserDefaultValues.Name,
	[FromQuery] CommonSortOrder SortOrder = CommonDefaultValues.SortOrder,
	[FromQuery] ChatsSortTerm SortTerm = ChatDefaultValues.SortTerm,
	[FromQuery] int Page = ChatDefaultValues.Page,
	[FromQuery] int PageSize = ChatDefaultValues.PageSize) : ISortableApiRequest<ChatsSortTerm>, IPaginatableApiRequest, ICurrentUserableApiRequest;
