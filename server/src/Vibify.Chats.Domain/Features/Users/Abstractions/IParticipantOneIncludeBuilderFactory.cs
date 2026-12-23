using Vibify.Chats.Domain.Features.Users.Helpers;

namespace Vibify.Chats.Domain.Features.Users.Abstractions;

public interface IParticipantOneIncludeBuilderFactory
{
	public ParticipantOneIncludeBuilder Create();
}
