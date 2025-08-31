using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TechChallangeSub.ContactRegistration.Application.Usecases;

namespace TechChallangeSub.ContactRegistration.Application.Extensions
{
    public static class StartupExtensions
    {
        public static void ConfigurationDomain(this IServiceCollection services)
        {
            services.TryAddScoped<IContactRegistrationUsecase, ContactRegistrationUsecase>();
        }
    }
}
