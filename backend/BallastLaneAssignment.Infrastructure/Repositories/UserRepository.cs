using System.Data.Common;
using BallastLaneAssignment.Domain.Entities;
using BallastLaneAssignment.Domain.Interfaces;
using BallastLaneAssignment.Infrastructure.Data;
using BallastLaneAssignment.Infrastructure.Extensions;
using BallastLaneAssignment.Infrastructure.Sql;

namespace BallastLaneAssignment.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ISqlDialect _dialect;

    public UserRepository(IDbConnectionFactory connectionFactory, ISqlDialect dialect)
    {
        _connectionFactory = connectionFactory;
        _dialect = dialect;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.GetUserByIdSql;
        cmd.AddParameter("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.GetUserByEmailSql;
        cmd.AddParameter("email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.GetUserByUsernameSql;
        cmd.AddParameter("username", username);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    public async Task<User> CreateAsync(User user)
    {
        await using var conn = _connectionFactory.CreateConnection();
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = _dialect.InsertUserSql;
        cmd.AddParameter("id", user.Id);
        cmd.AddParameter("username", user.Username);
        cmd.AddParameter("email", user.Email);
        cmd.AddParameter("passwordHash", user.PasswordHash);
        cmd.AddParameter("createdAt", user.CreatedAt);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        return MapFromReader(reader);
    }

    private static User MapFromReader(DbDataReader reader) => new()
    {
        Id = reader.GetGuid(0),
        Username = reader.GetString(1),
        Email = reader.GetString(2),
        PasswordHash = reader.GetString(3),
        CreatedAt = reader.GetDateTime(4)
    };
}

