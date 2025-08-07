namespace Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using FirstAlly.TransactionManager.Application.Common.Interfaces;
using FirstAlly.TransactionManager.Infrastructure.Data;
using FirstAlly.TransactionManager.Web.Services;
using ZymLabs.NSwag.FluentValidation;

public static class DependencyInjection
{
    public static IServiceCollection AddWorkerServices(this IServiceCollection services)
    {
        services.AddDatabaseDeveloperPageExceptionFilter();
        services.AddScoped<IUser, CurrentUser>();

        services.AddHttpContextAccessor();

        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>();

        services.AddScoped(provider =>
        {
            var validationRules = provider.GetService<IEnumerable<FluentValidationRule>>();
            var loggerFactory = provider.GetService<ILoggerFactory>();

            return new FluentValidationSchemaProcessor(provider, validationRules, loggerFactory);
        });

        // Customise default API behaviour
        services.Configure<ApiBehaviorOptions>(options =>
            options.SuppressModelStateInvalidFilter = true);



        return services;
    }


}
