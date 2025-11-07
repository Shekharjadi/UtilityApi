using Dapper;
using Microsoft.Data.SqlClient;
using UtilityApi.Models;

namespace UtilityApi.Endpoints
{
    public static class ErrorRecordsEndpoints
    {
        public static void MapErrorRecordEndpoints(this WebApplication app, string connString)
        {
            // ✅ GET all error records (optional filter by table name)
            app.MapGet("/MissingTabledata", async (string? tableName) =>
            {
                using var connection = new SqlConnection(connString);
                await connection.OpenAsync();

                string query = "SELECT * FROM ErrorRecords";
                if (!string.IsNullOrWhiteSpace(tableName))
                {
                    query += " WHERE TableName = @TableName";
                    var filtered = await connection.QueryAsync<ErrorRecord>(query, new { TableName = tableName });
                    return Results.Ok(filtered);
                }

                var allErrors = await connection.QueryAsync<ErrorRecord>(query);
                return Results.Ok(allErrors);
            })
            .WithTags("Error Records")
            .WithDescription("Get all error records or filter by table name (Customers, Products, Sales).");
        }
    }

  
}
