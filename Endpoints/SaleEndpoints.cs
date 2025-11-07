using Dapper;
using Microsoft.Data.SqlClient;

namespace UtilityApi.Endpoints
{
    public static class SaleEndpoints
    {
        public static void MapSaleEndpoints(this WebApplication app, string connString)
        {
            app.MapGet("/sales", async () =>
            {
                using var connection = new SqlConnection(connString);
                var sales = await connection.QueryAsync<Sale>("SELECT * FROM Sales");
                return Results.Ok(sales);
            })
            .WithTags("Sales");

            app.MapGet("/sales/{id}", async (string id) =>
            {
                using var connection = new SqlConnection(connString);
                var sale = await connection.QueryFirstOrDefaultAsync<Sale>(
                    "SELECT * FROM Sales WHERE SaleId = @SaleId", new { SaleId = id });
                return sale is not null ? Results.Ok(sale) : Results.NotFound();
            })
            .WithTags("Sales");
        }
    }
}
