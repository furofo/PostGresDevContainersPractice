using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Data.Common;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace PostgresAirApp;

/// <summary>
/// Intercepts all database commands and adds SQL comments with caller info
/// This allows you to trace queries back to specific code locations in pg_activity
/// </summary>
public class QueryTaggingInterceptor : DbCommandInterceptor
{
    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        TagCommand(command);
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        TagCommand(command);
        return new ValueTask<InterceptionResult<DbDataReader>>(result);
    }

    private static void TagCommand(DbCommand command)
    {
        // Get the calling method info from stack trace
        var stackTrace = new StackTrace(true);
        string? callerInfo = null;

        // Walk up the stack to find the first frame outside of EF Core AND outside of this interceptor
        for (int i = 0; i < stackTrace.FrameCount; i++)
        {
            var frame = stackTrace.GetFrame(i);
            var method = frame?.GetMethod();
            var declaringType = method?.DeclaringType;
            
            if (method != null && declaringType != null)
            {
                var typeName = declaringType.Name;
                var namespaceName = declaringType.Namespace ?? "";
                
                // Skip EF Core internals
                if (namespaceName.StartsWith("Microsoft.EntityFrameworkCore") ||
                    namespaceName.StartsWith("System.") ||
                    namespaceName.StartsWith("Microsoft.Extensions"))
                {
                    continue;
                }
                
                // Skip the interceptor itself
                if (typeName == nameof(QueryTaggingInterceptor))
                {
                    continue;
                }
                
                // Found a valid caller - could be Program, or top-level statements class
                var fileName = frame?.GetFileName();
                var lineNumber = frame?.GetFileLineNumber() ?? 0;
                var methodName = method.Name;
                
                // Clean up compiler-generated names
                if (typeName.StartsWith("<") || typeName.Contains("$"))
                {
                    typeName = "Program";
                }
                if (methodName.StartsWith("<") && methodName.Contains(">"))
                {
                    methodName = "Main";
                }
                if (methodName == "MoveNext") // Async state machine
                {
                    methodName = "Main";
                }
                
                if (!string.IsNullOrEmpty(fileName))
                {
                    fileName = System.IO.Path.GetFileName(fileName);
                    callerInfo = $"{typeName}.{methodName} ({fileName}:{lineNumber})";
                }
                else
                {
                    callerInfo = $"{typeName}.{methodName}";
                }
                break;
            }
        }

        // Add SQL comment with caller info and timestamp
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss.fff");
        var tag = callerInfo ?? "UnknownCaller";
        
        // Prepend comment to SQL query
        command.CommandText = $"/* App: PostgresAirApp | Caller: {tag} | Time: {timestamp} UTC */\n{command.CommandText}";
    }
}
