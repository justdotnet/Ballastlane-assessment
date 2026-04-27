namespace BallastLaneAssignment.Infrastructure.Sql;

public interface ISqlDialect
{
    // Task queries
    string GetAllTasksByUserIdSql { get; }
    string GetTaskByIdSql { get; }
    string InsertTaskSql { get; }
    string UpdateTaskSql { get; }
    string DeleteTaskSql { get; }

    // User queries
    string GetUserByIdSql { get; }
    string GetUserByEmailSql { get; }
    string GetUserByUsernameSql { get; }
    string InsertUserSql { get; }
    string CheckUserExistsByEmailSql { get; }
}
