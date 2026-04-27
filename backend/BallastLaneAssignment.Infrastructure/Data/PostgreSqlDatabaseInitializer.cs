using Npgsql;

namespace BallastLaneAssignment.Infrastructure.Data;

public class PostgreSqlDatabaseInitializer : IDatabaseInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PostgreSqlDatabaseInitializer(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync()
    {
        await using var conn = (NpgsqlConnection)_connectionFactory.CreateConnection();
        await conn.OpenAsync();

        using var cmd = new NpgsqlCommand(@"
            CREATE TABLE IF NOT EXISTS users (
                id UUID PRIMARY KEY,
                username VARCHAR(100) NOT NULL UNIQUE,
                email VARCHAR(255) NOT NULL UNIQUE,
                password_hash VARCHAR(255) NOT NULL,
                created_at TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE TABLE IF NOT EXISTS tasks (
                id UUID PRIMARY KEY,
                title VARCHAR(200) NOT NULL,
                description TEXT NOT NULL DEFAULT '',
                status VARCHAR(20) NOT NULL DEFAULT 'pending',
                due_date TIMESTAMP NOT NULL,
                user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
                created_at TIMESTAMP NOT NULL DEFAULT NOW(),
                updated_at TIMESTAMP NOT NULL DEFAULT NOW()
            );

            CREATE INDEX IF NOT EXISTS idx_tasks_user_id ON tasks(user_id);
        ", conn);

        await cmd.ExecuteNonQueryAsync();
        await SeedDataAsync(conn);
    }

    private static async Task SeedDataAsync(NpgsqlConnection conn)
    {
        using var checkCmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM users WHERE email = 'demo@example.com'", conn);
        var count = (long)(await checkCmd.ExecuteScalarAsync() ?? 0L);
        if (count > 0) return;

        var userId = Guid.NewGuid();
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Demo1234!");

        using var userCmd = new NpgsqlCommand(@"
            INSERT INTO users (id, username, email, password_hash, created_at)
            VALUES (@id, 'demo', 'demo@example.com', @hash, NOW())", conn);
        userCmd.Parameters.AddWithValue("id", userId);
        userCmd.Parameters.AddWithValue("hash", passwordHash);
        await userCmd.ExecuteNonQueryAsync();

        using var taskCmd = new NpgsqlCommand(@"
            INSERT INTO tasks (id, title, description, status, due_date, user_id, created_at, updated_at) VALUES
            (@t1, 'Set up project', 'Initialize the repository and configure CI/CD', 'completed', NOW() + INTERVAL '1 day', @uid, NOW(), NOW()),
            (@t2, 'Design database schema', 'Create ERD and write migration scripts', 'in-progress', NOW() + INTERVAL '3 days', @uid, NOW(), NOW()),
            (@t3, 'Build REST API', 'Implement all CRUD endpoints with authentication', 'pending', NOW() + INTERVAL '7 days', @uid, NOW(), NOW())", conn);
        taskCmd.Parameters.AddWithValue("t1", Guid.NewGuid());
        taskCmd.Parameters.AddWithValue("t2", Guid.NewGuid());
        taskCmd.Parameters.AddWithValue("t3", Guid.NewGuid());
        taskCmd.Parameters.AddWithValue("uid", userId);
        await taskCmd.ExecuteNonQueryAsync();
    }
}
