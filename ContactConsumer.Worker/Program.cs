using TechChallangeSub.ContactConsumer.Application.Extensions;
using TechChallangeSub.ContactConsumer.Infrastructure.Extensions;
using TechChallangeSub.ContactConsumer.Worker;
using TechChallangeSub.Shared.Context;
using TechChallangeSub.Shared.Context.Configurations;
using static TechChallangeSub.ContactConsumer.Application.Extensions.ApplicationVariables;

var builder = Host.CreateApplicationBuilder(args);
var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

builder.Services.AddHostedService<Worker>();
builder.Services.Configure<RabbitMqSettings>(
builder.Configuration.GetSection("RabbitMqSettings"));

builder.Services.AddApplication();
builder.Services.ConfigureDatabase(configuration.GetConnectionString("TechChallenge") ?? string.Empty);
builder.Services.AddInfrastructure();
builder.Services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

var host = builder.Build();
host.Run();
