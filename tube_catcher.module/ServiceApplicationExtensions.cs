using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using tube_catcher.core.Entities;

namespace tube_catcher.module
{
    public static class ServiceApplicationExtensions
    {
        public static void ConfigureApplicationApp(this IServiceCollection services)
        {
            services.AddAutoMapper(cfs => { }, Assembly.GetExecutingAssembly());
            services.AddMediatR(cfc => cfc.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        }
    }
}
