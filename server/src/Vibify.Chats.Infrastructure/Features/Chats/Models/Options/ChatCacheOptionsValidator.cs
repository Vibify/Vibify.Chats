using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Chats.Infrastructure.Features.Chats.Models.Options;

public class ChatCacheOptionsValidator : AbstractValidator<ChatCacheOptions>
{
	public ChatCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
