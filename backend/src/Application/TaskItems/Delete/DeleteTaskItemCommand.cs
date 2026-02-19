using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Application.Abstractions.Messaging;

namespace Application.TaskItems.Delete;

public sealed record DeleteTaskItemCommand(Guid TaskId) : ICommand<Guid>;
