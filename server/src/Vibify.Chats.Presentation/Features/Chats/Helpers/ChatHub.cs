using Vibify.Chats.Presentation.Features.Chats.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Vibify.Chats.Presentation.Features.Chats.Helpers;

[Authorize]
public class ChatHub : Hub<IChatHubClient>;
