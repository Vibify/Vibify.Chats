using Vibify.Chats.Tests.Features.Users.Assertions;

namespace Vibify.Chats.Infrastructure.Tests.Integration.Features.Users.Repositories;

public class AddUserCommandRepositoryIntegrationTests : BaseUserInfrastructureCommandIntegrationTest
{
	public AddUserCommandRepositoryIntegrationTests(ChatsWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	[Fact]
	public async Task AddAsync_ShouldAddUser_WhenCommandIsValid()
	{
		// Act
		await Repository.AddAsync(ParticipantOne, CancellationToken);
		var user = await ServiceScope.GetByIdAsync(ParticipantOneId, CancellationToken);

		// Assert
		user.ShouldSatisfy(ParticipantOne);
	}
}
