namespace FirstAlly.TransactionManager.Application.Commands;

public class CreateApiRequestLogCommandValidator : AbstractValidator<CreateApiRequestLogCommand>
{
    public CreateApiRequestLogCommandValidator() => this.RuleFor(v => v.ApiRequestLogId)
            .NotNull();

}

