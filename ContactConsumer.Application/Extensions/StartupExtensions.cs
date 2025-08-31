using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TechChallangeSub.ContactConsumer.Application.Consumers;
using TechChallangeSub.ContactConsumer.Application.Mappers;
using TechChallangeSub.ContactConsumer.Application.Usecases;
using TechChallangeSub.Shared.Dtos.Event;
using static TechChallangeSub.ContactConsumer.Application.Extensions.ApplicationVariables;

namespace TechChallangeSub.ContactConsumer.Application.Extensions
{
    public static class StartupExtensions
    {
        public static void AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IContactConsumerUsecase, ContactConsumerUsecase>();
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<ContactProfile>();
            });
            services.AddMassTransit(x =>
            {
                x.AddConsumer<InsertContactConsumer>();
                x.AddConsumer<DeleteContactConsumer>();
                x.AddConsumer<UpdateContactConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    var settings = context.GetRequiredService<IOptions<RabbitMqSettings>>().Value;
                    cfg.UseRawJsonSerializer();

                    cfg.Host(settings.RabbitHostName, settings.RabbitVirtualHost, h =>
                    {
                        h.Username(settings.RabbitUsername);
                        h.Password(settings.RabbitPassword);
                    });

                    cfg.Message<DeleteContactEventDto>(m =>
                    {
                        m.SetEntityName(settings.Deleted.Exchange);
                    });

                    cfg.ReceiveEndpoint(settings.Deleted.QueueName, e =>
                    {
                        e.ConfigureConsumeTopology = false;
                        e.PrefetchCount = (ushort)settings.Deleted.ThreadCount;

                        e.Bind(settings.Deleted.Exchange, x =>
                        {
                            x.RoutingKey = settings.Deleted.RoutingKey;
                            x.ExchangeType = "direct";
                        });
                        e.ConfigureConsumer<DeleteContactConsumer>(context);
                    });

                    cfg.Message<UpdateContactEventDto>(m =>
                    {
                        m.SetEntityName(settings.Updated.Exchange);
                    });

                    cfg.ReceiveEndpoint(settings.Updated.QueueName, e =>
                    {
                        e.ConfigureConsumeTopology = false;
                        e.PrefetchCount = (ushort)settings.Updated.ThreadCount;

                        e.Bind(settings.Updated.Exchange, x =>
                        {
                            x.RoutingKey = settings.Updated.RoutingKey;
                            x.ExchangeType = "direct";
                        });
                        e.ConfigureConsumer<UpdateContactConsumer>(context);
                    });

                    cfg.Message<InsertContactEventDto>(m =>
                    {
                        m.SetEntityName(settings.Inserted.Exchange);
                    });

                    cfg.ReceiveEndpoint(settings.Inserted.QueueName, e =>
                    {
                        e.ConfigureConsumeTopology = false;
                        e.PrefetchCount = (ushort)settings.Inserted.ThreadCount;

                        e.Bind(settings.Inserted.Exchange, x =>
                        {
                            x.RoutingKey = settings.Inserted.RoutingKey;
                            x.ExchangeType = "direct";
                        });
                        e.ConfigureConsumer<InsertContactConsumer>(context);
                    });
                });
            });
        }
    }
}
