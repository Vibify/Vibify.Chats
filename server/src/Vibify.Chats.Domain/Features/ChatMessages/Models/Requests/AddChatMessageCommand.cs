using Microsoft.AspNetCore.Http;

namespace Vibify.Chats.Domain.Features.ChatMessages.Models.Requests;

public record AddChatMessageCommand(ChatId Id, string Content, ICollection<IFormFile> Images);
