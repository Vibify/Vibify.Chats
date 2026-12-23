namespace Vibify.Chats.Presentation.Tests.Features.ChatMessages.Builders;

public class GetCurrentChatMessageByIdApiRequestBuilderFactory
{
	public GetCurrentChatMessageByIdApiRequestBuilder Create(ChatMessage chatMessage)
	{
		return new(chatMessage);
	}
}
