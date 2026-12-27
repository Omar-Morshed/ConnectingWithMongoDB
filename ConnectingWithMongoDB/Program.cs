using ConnectingWithMongoDB.Implementations;
using ConnectingWithMongoDB.Models;
using ConnectingWithMongoDB.Options;
using MongoDB.Driver;
using OpenApiUi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

/* builder.Services.AddOptions<MongoDbOptions>()
    .BindConfiguration("MongoDbSettings"); */

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// تسجيل MongoDB كـ Singleton
builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var connectionString = config["MongoDbSettings:ConnectionString"];
    var dbName = config["MongoDbSettings:DatabaseName"];

    var client = new MongoClient(connectionString);
    return client.GetDatabase(dbName);
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
/* if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseOpenApiUi(config =>
    {
        config.OpenApiSpecPath = "/openapi/v1.json";
    });
} */
app.MapOpenApi();
app.MapScalarApiReference();
app.UseOpenApiUi(config =>
{
    config.OpenApiSpecPath = "/openapi/v1.json";
});

// app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

/* // Endpoints سريعة للتجربة
app.MapGet("/products", async (IMongoDatabase db) =>
{
    var collection = db.GetCollection<Product>("Products");
    var products = await collection.Find(_ => true).ToListAsync();
    return Results.Ok(products);
});

app.MapPost("/products", async (IMongoDatabase db, Product product) =>
{
    var collection = db.GetCollection<Product>("Products");
    await collection.InsertOneAsync(product);
    return Results.Created($"/products/{product.Id}", product);
}); */

app.MapGet("/", () => Results.Redirect("/scalar/v1"));

app.MapControllers();

app.Run();