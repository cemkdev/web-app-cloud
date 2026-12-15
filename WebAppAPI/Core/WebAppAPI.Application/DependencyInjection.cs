using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using WebAppAPI.Application.Behaviors;

namespace WebAppAPI.Application
{
    public static class DependencyInjection
    {
        public static void AddApplicationServices(this IServiceCollection collection)
        {
            Assembly assembly = typeof(DependencyInjection).Assembly;

            collection.AddValidatorsFromAssembly(assembly);
            collection.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
        }
    }
}
