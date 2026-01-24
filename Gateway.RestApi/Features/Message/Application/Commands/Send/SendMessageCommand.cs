using WebApplication1.Shared.Application.Common.Abstractions;

namespace WebApplication1.Features.Message.Application.Commands.Send;

public class SendMessageCommand : ICommand<SendMessageResponseDto>
{
  public required string FromId { get; set; }
  public required string ToId { get; set; }
  public required string Message { get; set; }
}