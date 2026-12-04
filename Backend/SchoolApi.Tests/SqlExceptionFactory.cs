using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;

namespace SchoolApi.Tests;

/// <summary>SqlException has no public constructor, so tests build one via reflection.</summary>
public static class SqlExceptionFactory
{
    public static SqlException Create(string message = "Simulated database failure")
    {
        var ex = (SqlException)RuntimeHelpers.GetUninitializedObject(typeof(SqlException));
        typeof(Exception).GetField("_message", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(ex, message);
        return ex;
    }
}
