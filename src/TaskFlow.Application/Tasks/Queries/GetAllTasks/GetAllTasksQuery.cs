using MediatR;
using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Tasks.Queries.GetAllTasks;

public record GetAllTasksQuery() : IRequest<IEnumerable<TaskDto>>;