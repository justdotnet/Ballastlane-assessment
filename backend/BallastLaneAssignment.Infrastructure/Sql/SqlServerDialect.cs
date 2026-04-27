namespace BallastLaneAssignment.Infrastructure.Sql;

/// <summary>
/// SQL Server dialect. Uses OUTPUT INSERTED.* in place of PostgreSQL's RETURNING,
/// and GETUTCDATE() / DATEADD in place of NOW() / INTERVAL.
/// </summary>
public class SqlServerDialect : ISqlDialect
{
    private const string TaskColumnsPlain  = "id, title, description, status, due_date, user_id, created_at, updated_at";
    private const string TaskColumnsOutput = "INSERTED.id, INSERTED.title, INSERTED.description, INSERTED.status, INSERTED.due_date, INSERTED.user_id, INSERTED.created_at, INSERTED.updated_at";
    private const string UserColumnsPlain  = "id, username, email, password_hash, created_at";
    private const string UserColumnsOutput = "INSERTED.id, INSERTED.username, INSERTED.email, INSERTED.password_hash, INSERTED.created_at";

    public string GetAllTasksByUserIdSql =>
        $"SELECT {TaskColumnsPlain} FROM tasks WHERE user_id = @userId ORDER BY created_at DESC";

    public string GetTaskByIdSql =>
        $"SELECT {TaskColumnsPlain} FROM tasks WHERE id = @id";

    public string InsertTaskSql => $"""
        INSERT INTO tasks ({TaskColumnsPlain})
        OUTPUT {TaskColumnsOutput}
        VALUES (@id, @title, @description, @status, @dueDate, @userId, @createdAt, @updatedAt)
        """;

    public string UpdateTaskSql => $"""
        UPDATE tasks
        SET title = @title, description = @description, status = @status,
            due_date = @dueDate, updated_at = @updatedAt
        OUTPUT {TaskColumnsOutput}
        WHERE id = @id
        """;

    public string DeleteTaskSql =>
        "DELETE FROM tasks WHERE id = @id";

    public string GetUserByIdSql =>
        $"SELECT {UserColumnsPlain} FROM users WHERE id = @id";

    public string GetUserByEmailSql =>
        $"SELECT {UserColumnsPlain} FROM users WHERE email = @email";

    public string GetUserByUsernameSql =>
        $"SELECT {UserColumnsPlain} FROM users WHERE username = @username";

    public string InsertUserSql => $"""
        INSERT INTO users ({UserColumnsPlain})
        OUTPUT {UserColumnsOutput}
        VALUES (@id, @username, @email, @passwordHash, @createdAt)
        """;

    public string CheckUserExistsByEmailSql =>
        "SELECT COUNT(*) FROM users WHERE email = @email";
}
