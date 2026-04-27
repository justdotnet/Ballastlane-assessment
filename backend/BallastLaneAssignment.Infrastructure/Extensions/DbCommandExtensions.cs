using System.Data.Common;

namespace BallastLaneAssignment.Infrastructure.Extensions;

/// <summary>
/// Provider-agnostic helper so repositories never call NpgsqlCommand.Parameters.AddWithValue
/// or SqlCommand.Parameters.AddWithValue directly.
/// DbCommand.CreateParameter() is the ADO.NET-standard way to build parameters.
/// </summary>
public static class DbCommandExtensions
{
    public static void AddParameter(this DbCommand cmd, string name, object? value)
    {
        var parameter = cmd.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        cmd.Parameters.Add(parameter);
    }
}
