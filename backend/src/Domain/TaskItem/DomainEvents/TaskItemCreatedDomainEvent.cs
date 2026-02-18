using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel;

namespace Domain.TaskItem.DomainEvents;

public sealed record TaskItemCreatedDomainEvent(TaskItem TaskItem) : IDomainEvent;
