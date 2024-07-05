using System.Reflection;
using CRM_API.CommandHandlers;
using CRM_API.EntityFramework;
using CRM_API.QueryHandlers;
using Microsoft.OpenApi.Models;
using CRM_API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient();

builder.Services.AddTransient<AddressOrm>(provider =>
{
    var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
    return new AddressOrm(configuration);
});
builder.Services.AddTransient<UserOrm>(provider =>
{
    var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
    return new UserOrm(configuration);
});
builder.Services.AddTransient<PaymentOrm>(provider =>
{
    var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
    return new PaymentOrm(configuration);
});

builder.Services.AddTransient<ICreateUserCommandHandler, CreateUserCommandHandler>();
builder.Services.AddTransient<ILoginCommandHandler, LoginCommandHandler>();
builder.Services.AddTransient<ICreateAddressCommandHandler, CreateAddressCommandHandler>();
builder.Services.AddTransient<IGetSessionDetailsQueryHandler, GetSessionDetailsQueryHandler>();
builder.Services.AddTransient<ICreateCreditCardCommandHandler, CreateCreditCardCommandHandler>();
builder.Services.AddTransient<IGetAddressQueryHandler, GetAddressQueryHandler>();
builder.Services.AddTransient<LoginService>();


// Other service registrations
builder.Services.AddControllers();

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CRM-API", Version = "v1" });
    
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseHttpsRedirection();

// Configure the HTTP request pipeline.
// TODO: Uncomment if testing is done
// if (app.Environment.IsDevelopment())
// {
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(/*c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        c.RoutePrefix = string.Empty; // Serve the UI at the app's root
    }*/);
// }



app.UseHttpsRedirection();

app.UseAuthorization();

app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();