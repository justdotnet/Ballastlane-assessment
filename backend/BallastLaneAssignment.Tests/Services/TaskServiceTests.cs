using BallastLaneAssignment.Application.DTOs;
using BallastLaneAssignment.Application.Services;
using BallastLaneAssignment.Domain.Entities;
using BallastLaneAssignment.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace BallastLaneAssignment.Tests.Services;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repoMock = new();
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _service = new TaskService(_repoMock.Object);
    }

    [Fact]
    public async Task GetTasksByUserAsync_ReturnsOnlyUserTasks()
    {
        var userId = Guid.NewGuid();
        var tasks = new List<TaskItem>
        {
            new() { Id = Guid.NewGuid(), Title = "T1", Description = "D1", Status = "pending", DueDate = DateTime.UtcNow.AddDays(1), UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllByUserIdAsync(userId)).ReturnsAsync(tasks);

        var result = await _service.GetTasksByUserAsync(userId);

        result.Should().HaveCount(1);
        result.First().Title.Should().Be("T1");
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenTaskBelongsToDifferentUser()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, UserId = Guid.NewGuid(), Title = "T", Description = "", Status = "pending", DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);

        var result = await _service.GetTaskByIdAsync(taskId, Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateTaskAsync_ThrowsArgumentException_WhenTitleIsEmpty()
    {
        var dto = new CreateTaskDto { Title = "", Description = "Desc", Status = "pending", DueDate = DateTime.UtcNow.AddDays(1) };
        var userId = Guid.NewGuid();

        var act = async () => await _service.CreateTaskAsync(dto, userId);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*Title*");
    }

    [Fact]
    public async Task CreateTaskAsync_ThrowsArgumentException_WhenStatusIsInvalid()
    {
        var dto = new CreateTaskDto { Title = "Task", Description = "Desc", Status = "unknown", DueDate = DateTime.UtcNow.AddDays(1) };
        var userId = Guid.NewGuid();

        var act = async () => await _service.CreateTaskAsync(dto, userId);

        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*Status*");
    }

    [Fact]
    public async Task CreateTaskAsync_ReturnsCreatedTask_WhenValid()
    {
        var userId = Guid.NewGuid();
        var dto = new CreateTaskDto { Title = "New Task", Description = "Desc", Status = "pending", DueDate = DateTime.UtcNow.AddDays(3) };

        _repoMock.Setup(r => r.CreateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => t);

        var result = await _service.CreateTaskAsync(dto, userId);

        result.Title.Should().Be("New Task");
        result.UserId.Should().Be(userId);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task UpdateTaskAsync_ReturnsNull_WhenTaskNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TaskItem?)null);

        var result = await _service.UpdateTaskAsync(Guid.NewGuid(), new UpdateTaskDto { Title = "T", Description = "D", Status = "pending", DueDate = DateTime.UtcNow.AddDays(1) }, Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task DeleteTaskAsync_ReturnsFalse_WhenTaskBelongsToDifferentUser()
    {
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, UserId = Guid.NewGuid(), Title = "T", Description = "", Status = "pending", DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);

        var result = await _service.DeleteTaskAsync(taskId, Guid.NewGuid());

        result.Should().BeFalse();
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeleteTaskAsync_ReturnsTrue_WhenOwnerDeletes()
    {
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var task = new TaskItem { Id = taskId, UserId = userId, Title = "T", Description = "", Status = "pending", DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _repoMock.Setup(r => r.DeleteAsync(taskId)).ReturnsAsync(true);

        var result = await _service.DeleteTaskAsync(taskId, userId);

        result.Should().BeTrue();
    }
}
