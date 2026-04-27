using BallastLaneAssignment.Application.DTOs;
using BallastLaneAssignment.Application.Interfaces;
using BallastLaneAssignment.Domain.Entities;
using BallastLaneAssignment.Domain.Interfaces;

namespace BallastLaneAssignment.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByUserAsync(Guid userId)
    {
        var tasks = await _taskRepository.GetAllByUserIdAsync(userId);
        return tasks.Select(MapToDto);
    }

    public async Task<TaskDto?> GetTaskByIdAsync(Guid id, Guid userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null || task.UserId != userId)
            return null;
        return MapToDto(task);
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, Guid userId)
    {
        ValidateTaskDto(dto);

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Status = dto.Status,
            DueDate = dto.DueDate,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _taskRepository.CreateAsync(task);
        return MapToDto(created);
    }

    public async Task<TaskDto?> UpdateTaskAsync(Guid id, UpdateTaskDto dto, Guid userId)
    {
        ValidateUpdateDto(dto);

        var existing = await _taskRepository.GetByIdAsync(id);
        if (existing is null || existing.UserId != userId)
            return null;

        existing.Title = dto.Title.Trim();
        existing.Description = dto.Description.Trim();
        existing.Status = dto.Status;
        existing.DueDate = dto.DueDate;
        existing.UpdatedAt = DateTime.UtcNow;

        var updated = await _taskRepository.UpdateAsync(existing);
        return updated is null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteTaskAsync(Guid id, Guid userId)
    {
        var existing = await _taskRepository.GetByIdAsync(id);
        if (existing is null || existing.UserId != userId)
            return false;

        return await _taskRepository.DeleteAsync(id);
    }

    private static void ValidateTaskDto(CreateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");
        if (dto.Title.Length > 200)
            throw new ArgumentException("Title must not exceed 200 characters.");
        if (!IsValidStatus(dto.Status))
            throw new ArgumentException("Status must be 'pending', 'in-progress', or 'completed'.");
        if (dto.DueDate == default)
            throw new ArgumentException("DueDate is required.");
    }

    private static void ValidateUpdateDto(UpdateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");
        if (dto.Title.Length > 200)
            throw new ArgumentException("Title must not exceed 200 characters.");
        if (!IsValidStatus(dto.Status))
            throw new ArgumentException("Status must be 'pending', 'in-progress', or 'completed'.");
        if (dto.DueDate == default)
            throw new ArgumentException("DueDate is required.");
    }

    private static bool IsValidStatus(string status) =>
        status is "pending" or "in-progress" or "completed";

    private static TaskDto MapToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        DueDate = task.DueDate,
        UserId = task.UserId,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt
    };
}
