using FluentValidation;

namespace WebApplication1.Features.Message.Application.Commands.Send;

public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
  public SendMessageCommandValidator()
  {

  }
}