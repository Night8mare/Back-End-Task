using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using StudentProgress.Application.Common.Behaviours;
using StudentProgress.Application.Common.Services.Tokens;
using System.Reflection;

namespace StudentProgress.Application
{
    public static class ConfigurationServicesApplication
    {
        public static IServiceCollection AddApplicationServices (this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddMediatR(ctg =>
            {
                ctg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                ctg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            });
            services.AddHttpContextAccessor();
            services.AddScoped<ITokenService, TokenService>();
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            return services;
        }
    }
}
