using Vibify.Common.Tests.Features.DataAttributes.Strings.InvalidEmail;

namespace Vibify.Chats.Tests.Features.Users.DataAttributes.Email;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserEmailInvalidWithMessageDataAttribute : InvalidEmailStringWithMessageDataAttribute
{
}
