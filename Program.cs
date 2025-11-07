using UtilityApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ Configure Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
var connString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                 throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

app.UseHttpsRedirection();


// ✅ Register Endpoints
app.MapExcelUploadEndpoints(connString);
//app.MapCustomerEndpoints(connString);
//app.MapProductEndpoints(connString);
//app.MapSaleEndpoints(connString);

// ✅ Add ErrorRecords GET endpoint
app.MapErrorRecordEndpoints(connString);



app.Run();
