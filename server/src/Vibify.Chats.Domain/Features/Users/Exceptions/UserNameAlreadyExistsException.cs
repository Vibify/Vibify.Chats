using Vibify.Chats.Domain.Features.Users.Utilities;

namespace Vibify.Chats.Domain.Features.Users.Exceptions;

public class UserNameAlreadyExistsException : ConflictException
{
	public UserNameAlreadyExistsException(Name name)
		: base(UserExceptionErrorMessages.GetNameAlreadyExistsMessage(name))
	{
	}
}
