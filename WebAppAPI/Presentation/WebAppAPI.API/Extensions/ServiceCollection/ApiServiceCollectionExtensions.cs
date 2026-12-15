using Microsoft.AspNetCore.Mvc;
using WebAppAPI.API.Filters;
using WebAppAPI.Application.Options.Client;

namespace WebAppAPI.API.Extensions.ServiceCollection
{
    public static class ApiServiceCollectionExtensions
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            var clientOptions = configuration
                .GetSection(ClientOptions.SectionName)
                .Get<ClientOptions>()
                ?? throw new InvalidOperationException($"{ClientOptions.SectionName} configuration is missing.");

            var allowedOrigin = clientOptions.AngularUrl;

            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins(allowedOrigin)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            services.AddControllers(options =>
            {
                options.Filters.Add<RolePermissionFilter>();
            });

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .Select(entry => KeyValuePair.Create(
                            entry.Key,
                            entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray()))
                        .ToArray();

                    return new BadRequestObjectResult(errors);
                };
            });

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
    }
}
