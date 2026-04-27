using System.Data.Common;

namespace BallastLaneAssignment.Infrastructure.Data;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}
