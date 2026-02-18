using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Messaging;

namespace Application.TaskItems.GetById;

public sealed record GetTaskItemByIdQuery(Guid TaskId) : IQuery<GetTaskItemByIdResponse>;
