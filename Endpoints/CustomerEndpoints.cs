using Dapper;
using Microsoft.Data.SqlClient;

namespace UtilityApi.Endpoints
{
    public static class CustomerEndpoints
    {
        public static void MapCustomerEndpoints(this WebApplication app, string connString)
        {
            app.MapGet("/customers", async () =>
            {
                using var connection = new SqlConnection(connString);
                var customers = await connection.QueryAsync<Customer>("SELECT * FROM Customers");
                return Results.Ok(customers);
            })
            .WithTags("Customers");

            app.MapGet("/customers/{id}", async (string id) =>
            {
                using var connection = new SqlConnection(connString);
                var customer = await connection.QueryFirstOrDefaultAsync<Customer>(
                    "SELECT * FROM Customers WHERE CustomerId = @CustomerId", new { CustomerId = id });
                return customer is not null ? Results.Ok(customer) : Results.NotFound();
            })
            .WithTags("Customers");
        }
    }
}
