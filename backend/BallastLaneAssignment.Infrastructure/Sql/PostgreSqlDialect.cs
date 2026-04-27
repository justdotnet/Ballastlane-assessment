namespace BallastLaneAssignment.Infrastructure.Sql;

/// <summary>
/// PostgreSQL dialect. Uses RETURNING for insert/update so a single round-trip
/// both writes and reads back the persisted row.
/// </summary>
public class PostgreSqlDialect : ISqlDialect
{
    private const string TaskColumns = "id, title, description, status, due_date, user_id, created_at, updated_at";
    private const string UserColumns = "id, username, email, password_hash, created_at";

    public string GetAllTasksByUserIdSql =>
        $"SELECT {TaskColumns} FROM tasks WHERE user_id = @userId ORDER BY created_at DESC";

    public string GetTaskByIdSql =>
        $"SELECT {TaskColumns} FROM tasks WHERE id = @id";

    public string InsertTaskSql => $"""
        INSERT INTO tasks ({TaskColumns})
        VALUES (@id, @title, @description, @status, @dueDate, @userId, @createdAt, @updatedAt)
        RETURNING {TaskColumns}
        """;

    public string UpdateTaskSql => $"""
        UPDATE tasks
        SET title = @title, description = @description, status = @status,
            due_date = @dueDate, updated_at = @updatedAt
        WHERE id = @id
        RETURNING {TaskColumns}
        """;

    public string DeleteTaskSql =>
        "DELETE FROM tasks WHERE id = @id";

    public string GetUserByIdSql =>
        $"SELECT {UserColumns} FROM users WHERE id = @id";

    public string GetUserByEmailSql =>
        $"SELECT {UserColumns} FROM users WHERE email = @email";

    public string GetUserByUsernameSql =>
        $"SELECT {UserColumns} FROM users WHERE username = @username";

    public string InsertUserSql => $"""
        INSERT INTO users ({UserColumns})
        VALUES (@id, @username, @email, @passwordHash, @createdAt)
        RETURNING {UserColumns}
        """;

    public string CheckUserExistsByEmailSql =>
        "SELECT COUNT(*) FROM users WHERE email = @email";
}
