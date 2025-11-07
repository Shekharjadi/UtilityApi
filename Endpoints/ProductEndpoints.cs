using Dapper;
using Microsoft.Data.SqlClient;

namespace UtilityApi.Endpoints
{
    public static class ProductEndpoints
    {
        public static void MapProductEndpoints(this WebApplication app, string connString)
        {
            app.MapGet("/products", async () =>
            {
                using var connection = new SqlConnection(connString);
                var products = await connection.QueryAsync<Product>("SELECT * FROM Products");
                return Results.Ok(products);
            })
            .WithTags("Products");

            app.MapGet("/products/{id}", async (string id) =>
            {
                using var connection = new SqlConnection(connString);
                var product = await connection.QueryFirstOrDefaultAsync<Product>(
                    "SELECT * FROM Products WHERE ProductId = @ProductId", new { ProductId = id });
                return product is not null ? Results.Ok(product) : Results.NotFound();
            })
            .WithTags("Products");
        }
    }
}
