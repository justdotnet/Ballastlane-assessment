using Microsoft.Data.SqlClient;

namespace BallastLaneAssignment.Infrastructure.Data;

public class SqlServerDatabaseInitializer : IDatabaseInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;

    public SqlServerDatabaseInitializer(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync()
    {
        await using var conn = (SqlConnection)_connectionFactory.CreateConnection();
        await conn.OpenAsync();

        // SQL Server does not support CREATE TABLE IF NOT EXISTS; use sys.tables check instead
        await using var schemaCmd = new SqlCommand(@"
            IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'users')
            CREATE TABLE users (
                id UNIQUEIDENTIFIER PRIMARY KEY,
                username NVARCHAR(100) NOT NULL,
                email NVARCHAR(255) NOT NULL,
                password_hash NVARCHAR(255) NOT NULL,
                created_at DATETIME2 NOT NULL DEFAULT GETUTCDATE()
            );

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_users_username')
            ALTER TABLE users ADD CONSTRAINT UQ_users_username UNIQUE (username);

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_users_email')
            ALTER TABLE users ADD CONSTRAINT UQ_users_email UNIQUE (email);

            IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'tasks')
            CREATE TABLE tasks (
                id UNIQUEIDENTIFIER PRIMARY KEY,
                title NVARCHAR(200) NOT NULL,
                description NVARCHAR(MAX) NOT NULL DEFAULT N'',
                status NVARCHAR(20) NOT NULL DEFAULT 'pending',
                due_date DATETIME2 NOT NULL,
                user_id UNIQUEIDENTIFIER NOT NULL
                    REFERENCES users(id) ON DELETE CASCADE,
                created_at DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
                updated_at DATETIME2 NOT NULL DEFAULT GETUTCDATE()
            );

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'idx_tasks_user_id')
            CREATE INDEX idx_tasks_user_id ON tasks(user_id);
        ", conn);

        await schemaCmd.ExecuteNonQueryAsync();
        await SeedDataAsync(conn);
    }

    private static async Task SeedDataAsync(SqlConnection conn)
    {
        await using var checkCmd = new SqlCommand(
            "SELECT COUNT(*) FROM users WHERE email = 'demo@example.com'", conn);
        var count = (int)(await checkCmd.ExecuteScalarAsync() ?? 0);
        if (count > 0) return;

        var userId = Guid.NewGuid();
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Demo1234!");

        await using var userCmd = new SqlCommand(@"
            INSERT INTO users (id, username, email, password_hash, created_at)
            VALUES (@id, 'demo', 'demo@example.com', @hash, GETUTCDATE())", conn);
        userCmd.Parameters.AddWithValue("@id", userId);
        userCmd.Parameters.AddWithValue("@hash", passwordHash);
        await userCmd.ExecuteNonQueryAsync();

        await using var taskCmd = new SqlCommand(@"
            INSERT INTO tasks (id, title, description, status, due_date, user_id, created_at, updated_at) VALUES
            (@t1, 'Set up project',          'Initialize the repository and configure CI/CD',   'completed',   DATEADD(day, 1, GETUTCDATE()), @uid, GETUTCDATE(), GETUTCDATE()),
            (@t2, 'Design database schema',  'Create ERD and write migration scripts',          'in-progress', DATEADD(day, 3, GETUTCDATE()), @uid, GETUTCDATE(), GETUTCDATE()),
            (@t3, 'Build REST API',          'Implement all CRUD endpoints with authentication','pending',     DATEADD(day, 7, GETUTCDATE()), @uid, GETUTCDATE(), GETUTCDATE())", conn);
        taskCmd.Parameters.AddWithValue("@t1", Guid.NewGuid());
        taskCmd.Parameters.AddWithValue("@t2", Guid.NewGuid());
        taskCmd.Parameters.AddWithValue("@t3", Guid.NewGuid());
        taskCmd.Parameters.AddWithValue("@uid", userId);
        await taskCmd.ExecuteNonQueryAsync();
    }
}
