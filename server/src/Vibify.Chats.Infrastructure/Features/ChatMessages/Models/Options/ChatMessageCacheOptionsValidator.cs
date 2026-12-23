using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Chats.Infrastructure.Features.ChatMessages.Models.Options;

public class ChatMessageCacheOptionsValidator : AbstractValidator<ChatMessageCacheOptions>
{
	public ChatMessageCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
