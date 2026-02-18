using System;
using System.Collections.Generic;
using System.Text;
using Domain.TaskItem;
using FluentValidation;

namespace Application.TaskItems.Create;

public class CreateTaskItemCommandValidator : AbstractValidator<CreateTaskItemCommand>
{
    public CreateTaskItemCommandValidator()
    {
        RuleFor(c => c.Title).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Description).NotEmpty().MaximumLength(500);
        RuleFor(c => c.DueDate).NotEmpty().GreaterThan(DateTime.UtcNow);
        RuleFor(c => c.Priority).NotEmpty().IsInEnum();
        RuleFor(c => c.Status).NotEmpty().IsInEnum();
    }
}
