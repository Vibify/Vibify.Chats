using Vibify.Chats.Presentation.Features.ChatMessages.Extensions;
using Vibify.Chats.Presentation.Features.Chats.Extensions;
using Vibify.Common.Presentation.Features.AccessTokens.Extensions;
using Vibify.Common.Presentation.Features.Controllers.Extensions;
using Vibify.Common.Presentation.Features.Databases.Extensions;
using Vibify.Common.Presentation.Features.Exceptions.Extensions;

namespace Vibify.Chats.Presentation.Features.Common.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication UsePresentation()
		{
			return application
				.UseForwardedHeaderPolicies()
				.UseExceptions()
				.UseCorsPolicies()
				.UseAccessTokens()
				.UseRateLimiterPolicies()
				.MapApiControllers()
				.MapHealthCheckEndpoints()
				.MapChatHub()
				.MapChatMessageHub();
		}

		public async Task RunPresentationAsync(CancellationToken cancellationToken)
		{
			await application.UseDatabaseInitializerAsync(cancellationToken);

			await application.UseDatabaseSeederAsync(cancellationToken);

			await application.StartAsync(cancellationToken);

			await application.WaitForShutdownAsync(cancellationToken);
		}
	}
}
