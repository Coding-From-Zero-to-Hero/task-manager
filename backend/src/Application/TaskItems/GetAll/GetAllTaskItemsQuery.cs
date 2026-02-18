using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Messaging;
using SharedKernel;

namespace Application.TaskItems.GetAll;

public record GetAllTaskItemsQuery : IQuery<GetAllTaskItemsQueryResponse>;
