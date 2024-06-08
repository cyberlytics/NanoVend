using MongoDB.Driver;
using OrderProcessingAPI.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Database connection
var mongoConnectionString = builder.Configuration.GetSection("DBConnection:ConnectionString").Value;
builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoConnectionString));
// Register shoppingCartService as a scoped service
builder.Services.AddScoped<ShoppingCartService>(serviceProvider =>
{
    var mongoClient = serviceProvider.GetRequiredService<IMongoClient>();
    var databaseName = builder.Configuration["DBConnection:DatabaseName"];
    var collectionName = builder.Configuration["DBConnection:ShoppingCartCollectionName"];
    return new ShoppingCartService(mongoClient, databaseName, collectionName);
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();