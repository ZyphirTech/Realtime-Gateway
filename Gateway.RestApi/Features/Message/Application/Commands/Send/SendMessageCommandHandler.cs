using System.Text;
using System.Text.Json;
using NATS.Client;
using WebApplication1.Shared.Application.Common.Abstractions;
using WebApplication1.Shared.Application.Common.ResultsHandler;

namespace WebApplication1.Features.Message.Application.Commands.Send;

public class SendMessageCommandHandler(IConnection nc) : ICommandHandler<SendMessageCommand, SendMessageResponseDto>
{
  public async Task<Result<SendMessageResponseDto>> Handle(SendMessageCommand command, CancellationToken cancellationToken = default)
  {
    var json = JsonSerializer.Serialize(new { command.FromId, command.ToId, command.Message });

    nc.Publish("chat.message", Encoding.UTF8.GetBytes(json));

    return await Task.FromResult(Result.Success(new SendMessageResponseDto()));
  }
}