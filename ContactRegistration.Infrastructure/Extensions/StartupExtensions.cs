using TechChallangeSub.ContactRegistration.Application.Repositories;
using TechChallangeSub.ContactRegistration.Infrastructure.MessageBus;
using TechChallangeSub.ContactRegistration.Infrastructure.Repositories;
using MassTransit;
using MassTransit.Transports.Fabric;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using static TechChallangeSub.ContactRegistration.Infrastructure.Configuration.ApplicationVariables;

namespace TechChallangeSub.ContactRegistration.Infrastructure.Extensions
{
    public static class StartupExtensions
    {
        public static void ConfigurationRepository(this IServiceCollection services)
        {
            services.AddScoped<IContactRegistrationRepository, ContactRegistrationRepository>();
        }

        public static void ConfigurationEvents(this IServiceCollection services)
        {
            var exchangeType = ExchangeType.Direct.ToString();
            services.AddScoped<IEventPublisher, EventPublisher>();
            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    var settings = context.GetRequiredService<IOptions<RabbitMqSettings>>().Value;

                    cfg.Host(settings.RabbitHostName, settings.RabbitVirtualHost, h =>
                    {
                        h.Username(settings.RabbitUsername);
                        h.Password(settings.RabbitPassword);
                    });

                    cfg.ExchangeType = "direct";                    
                });
            });
        }
    }
}
