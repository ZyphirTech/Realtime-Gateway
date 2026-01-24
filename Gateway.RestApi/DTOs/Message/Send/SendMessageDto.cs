using WebApplication1.Features.Message.Application.Commands.Send;

namespace WebApplication1.DTOs.Message.Send;

public record SendMessageDto(
    string FromId,
    string ToId,
    string Content
);

public static class SendMessageToCommand
{
  public static SendMessageCommand MapToCommand(this SendMessageDto dto)
  {
    return new SendMessageCommand
    {
      FromId = dto.FromId,
      ToId = dto.ToId,
      Message = dto.Content
    };
  }
}