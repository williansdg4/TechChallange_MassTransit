using Microsoft.Extensions.DependencyInjection;
using TechChallangeSub.ContactConsumer.Application.Repositories;
using TechChallangeSub.ContactConsumer.Infrastructure.Repositories;

namespace TechChallangeSub.ContactConsumer.Infrastructure.Extensions
{
    public static class StartupExtensions
    {
        public static void AddInfrastructure(this IServiceCollection service)
        {
            service.AddScoped<IContactConsumerRepository, ContactConsumerRepository>();
        }
    }
}
