using System;
using System.Collections.Generic;
using System.Text;
using SharedKernel;

namespace Domain.TaskItem.DomainEvents;

public sealed record TaskItemUpdatedDomainEvent(TaskItem TaskItem) : IDomainEvent;
