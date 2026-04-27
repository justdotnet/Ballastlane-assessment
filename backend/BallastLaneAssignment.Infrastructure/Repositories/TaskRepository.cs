using System.Data.Common;
using BallastLaneAssignment.Domain.Entities;
using BallastLaneAssignment.Domain.Interfaces;
using BallastLaneAssignment.Infrastructure.Data;
using BallastLaneAssignment.Infrastructure.Extensions;
using BallastLaneAssignment.Infrastructure.Sql;

namespace BallastLaneAssignment.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ISqlDialect _dialect;

    public TaskRepository(IDbConnectionFactory connectionFactory, ISqlDialect dialect)
    {
        _connectionFactory = connectionFactory;
        _dialect = dialect;
    }

    public async Task<IEnumerable<TaskItem>> GetAllByUserIdAsync(Guid userId)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.GetAllTasksByUserIdSql;
        cmd.AddParameter("userId", userId);

        var tasks = new List<TaskItem>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            tasks.Add(MapFromReader(reader));

        return tasks;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.GetTaskByIdSql;
        cmd.AddParameter("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.InsertTaskSql;
        cmd.AddParameter("id", task.Id);
        cmd.AddParameter("title", task.Title);
        cmd.AddParameter("description", task.Description);
        cmd.AddParameter("status", task.Status);
        cmd.AddParameter("dueDate", task.DueDate);
        cmd.AddParameter("userId", task.UserId);
        cmd.AddParameter("createdAt", task.CreatedAt);
        cmd.AddParameter("updatedAt", task.UpdatedAt);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        return MapFromReader(reader);
    }

    public async Task<TaskItem?> UpdateAsync(TaskItem task)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.UpdateTaskSql;
        cmd.AddParameter("id", task.Id);
        cmd.AddParameter("title", task.Title);
        cmd.AddParameter("description", task.Description);
        cmd.AddParameter("status", task.Status);
        cmd.AddParameter("dueDate", task.DueDate);
        cmd.AddParameter("updatedAt", task.UpdatedAt);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.DeleteTaskSql;
        cmd.AddParameter("id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static TaskItem MapFromReader(DbDataReader reader) => new()
    {
        Id = reader.GetGuid(0),
        Title = reader.GetString(1),
        Description = reader.GetString(2),
        Status = reader.GetString(3),
        DueDate = reader.GetDateTime(4),
        UserId = reader.GetGuid(5),
        CreatedAt = reader.GetDateTime(6),
        UpdatedAt = reader.GetDateTime(7)
    };
}

