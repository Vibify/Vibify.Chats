using Vibify.Chats.Domain.Features.Users.Utilities;

namespace Vibify.Chats.Domain.Features.Users.Exceptions;

public class UserAlreadyExistsException : ConflictException
{
	public UserAlreadyExistsException(UserId id)
		: base(UserExceptionErrorMessages.GetAlreadyExistsMessage(id))
	{
	}
}
