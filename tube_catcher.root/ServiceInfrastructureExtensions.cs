using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using tube_catcher.core.Interfaces.Messages;
using tube_catcher.core.Interfaces.Repositories;
using tube_catcher.module.Interfaces;
using tube_catcher.root.Context;
using tube_catcher.root.DTOs;
using tube_catcher.root.RabbitMq;
using tube_catcher.root.Repositories;
using tube_catcher.root.Services;

namespace tube_catcher.root
{
    public static class ServiceInfrastructureExtensions
    {
        public static IServiceCollection ConfigurePersistenceApp(this IServiceCollection services, IConfiguration configuration)
        {
            //Database
            var connectionString = configuration.GetConnectionString("SqlServer");
            services.AddDbContext<SqlContext>(options =>
                options.UseSqlServer(
                    connectionString,
                    b => b.MigrationsAssembly(
                        typeof(ServiceInfrastructureExtensions).Assembly.FullName)));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserRepository, UserRepository>();

            //RabbitMQ
            services.Configure<RabbitMqSettingsDto>(configuration.GetSection("RabbitMqConfig"));
            services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
            services.AddTransient(typeof(IMessagePublisher<>), typeof(RabbitMqPublisher<>));

            //Jwt
            services.Configure<JwtSettingsDto>(configuration.GetSection("Jwt"));
            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}
