using BallastLaneAssignment.Application.DTOs;

namespace BallastLaneAssignment.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetTasksByUserAsync(Guid userId);
    Task<TaskDto?> GetTaskByIdAsync(Guid id, Guid userId);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, Guid userId);
    Task<TaskDto?> UpdateTaskAsync(Guid id, UpdateTaskDto dto, Guid userId);
    Task<bool> DeleteTaskAsync(Guid id, Guid userId);
}
