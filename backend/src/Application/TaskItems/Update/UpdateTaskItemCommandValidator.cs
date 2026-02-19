using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace Application.TaskItems.Update;

public class UpdateTaskItemCommandValidator : AbstractValidator<UpdateTaskItemCommand>
{
    public UpdateTaskItemCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.Title).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Description).NotEmpty().MaximumLength(500);
        RuleFor(c => c.DueDate).GreaterThan(DateTime.UtcNow);
        RuleFor(c => c.Priority).IsInEnum();
        RuleFor(c => c.Status).IsInEnum();
    }
}
