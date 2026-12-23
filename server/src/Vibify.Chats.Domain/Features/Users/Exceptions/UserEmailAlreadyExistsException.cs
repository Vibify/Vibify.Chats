using Vibify.Chats.Domain.Features.Users.Utilities;

namespace Vibify.Chats.Domain.Features.Users.Exceptions;

public class UserEmailAlreadyExistsException : ConflictException
{
	public UserEmailAlreadyExistsException(Email email)
		: base(UserExceptionErrorMessages.GetEmailAlreadyExistsMessage(email))
	{
	}
}
