using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs.Message.Send;
using WebApplication1.Features.Message.Application.Commands.Send;
using WebApplication1.Shared.Application.Common.Abstractions;

namespace WebApplication1.Endpoints;

public static class MessageEndpoints
{
  public static void MapMessageEndpoints(this WebApplication app)
  {
    var messageGroup = app.MapGroup("/messages")
        .WithTags("Message")
        .WithOpenApi();

    messageGroup.MapPost("/", async ([FromBody] SendMessageDto dto, [FromServices] ICommandHandler<SendMessageCommand, SendMessageResponseDto> handler) =>
        {
          var command = dto.MapToCommand();
          var result = await handler.Handle(command);
          return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        })
    .WithOpenApi(operation => new(operation)
    {
      Summary = "Sends a message",
      Description = "Sends a message in the system",
      Tags = [new() { Name = "Message" }]
    });
  }
}