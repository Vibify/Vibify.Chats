using Vibify.Chats.Application.Features.Common.Extensions;
using Vibify.Chats.Domain.Features.Common.Extensions;
using Vibify.Chats.Infrastructure.Features.Common.Extensions;
using Vibify.Chats.Presentation.Features.Common.Extensions;
using Vibify.Common.Infrastructure.Features.Telemetries.Extensions;
using Vibify.Common.Presentation.Features.Common.Extensions;
using Vibify.Common.Presentation.Features.Telemetries.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSecrets();

builder.Services
	.AddDomain()
	.AddApplication()
	.AddInfrastructure(builder.Configuration, builder.Environment)
	.AddPresentation(builder.Configuration);

builder.Host
	.UseTelemetries()
	.UseServiceProviders();

builder.Logging.AddTelemetries(builder.Configuration, builder.Environment);

var app = builder.Build();

await app
	.UsePresentation()
	.RunPresentationAsync(CancellationToken.None);


// Utils for testing
public partial class Program
{
	private Program()
	{
	}
}
