using System.Reflection;
using Microsoft.OpenApi.Models;
using TechChallangeSub.ContactRegistration.Api.Mappers;
using TechChallangeSub.ContactRegistration.Application.Extensions;
using TechChallangeSub.ContactRegistration.Infrastructure.Extensions;
using TechChallangeSub.Shared.Context;
using static TechChallangeSub.ContactRegistration.Infrastructure.Configuration.ApplicationVariables;
using TechChallangeSub.Shared.Context.Configurations;

var builder = WebApplication.CreateBuilder(args);

var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TechChallenge - Sub" });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<ContactProfile>();
});
builder.Services.Configure<RabbitMqSettings>(
    builder.Configuration.GetSection("RabbitMqSettings"));
builder.Services.ConfigurationDomain();
builder.Services.ConfigurationRepository();
builder.Services.ConfigurationEvents();
builder.Services.AddScoped<IApplicationDbContext, ApplicationDbContext>();
builder.Services.ConfigureDatabase(configuration.GetConnectionString("TechChallenge") ?? string.Empty);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHealthChecks("/api/health");

app.UseAuthorization();

app.MapControllers();

app.Run();
