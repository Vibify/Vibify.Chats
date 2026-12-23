using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using Vibify.Chats.Presentation.Features.Chats.Abstractions;

namespace Vibify.Chats.Presentation.Features.Chats.Helpers;

[Authorize]
public class ChatHub : Hub<IChatHubClient>;
