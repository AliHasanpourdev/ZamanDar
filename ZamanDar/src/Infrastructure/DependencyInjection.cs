using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Npgsql;
using ZamanDar.Application.Common.Interfaces;
using ZamanDar.Domain.Enums;
using ZamanDar.Infrastructure.Data;
using ZamanDar.Infrastructure.Data.Interceptors;
using ZamanDar.Infrastructure.Identity;
using TaskStatus = ZamanDar.Domain.Enums.TaskStatus;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    private const string BearerAndApplicationScheme = "Identity.BearerAndApplication";

    public static void AddInfrastructureServices(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(Services.Database);
        Guard.Against.Null(connectionString, message: $"Connection string '{Services.Database}' not found.");

        builder.Services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        builder.Services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

        // Enums are stored as native PostgreSQL enum types (project_role, task_status,
        // reminder_channel). They are mapped on the data source so Npgsql knows the CLR types.
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.MapEnum<ProjectRole>("project_role");
        dataSourceBuilder.MapEnum<TaskStatus>("task_status");
        dataSourceBuilder.MapEnum<ReminderChannel>("reminder_channel");
        var dataSource = dataSourceBuilder.Build();

        builder.Services.AddSingleton(dataSource);

        builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseNpgsql(sp.GetRequiredService<NpgsqlDataSource>(), npgsql =>
            {
                // EF 9+ needs the same mapping here: it drives the model and the database creation.
                npgsql.MapEnum<ProjectRole>("project_role");
                npgsql.MapEnum<TaskStatus>("task_status");
                npgsql.MapEnum<ReminderChannel>("reminder_channel");
            });
            options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        });

        builder.EnrichNpgsqlDbContext<ApplicationDbContext>();

        builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        builder.Services.AddScoped<ApplicationDbContextInitialiser>();

        var authentication = builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = BearerAndApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            })
            .AddPolicyScheme(BearerAndApplicationScheme, displayName: null, configureOptions: options =>
            {
                options.ForwardDefaultSelector = context =>
                    context.Request.Headers.Authorization.ToString().StartsWith("Bearer ", StringComparison.Ordinal)
                        ? IdentityConstants.BearerScheme
                        : IdentityConstants.ApplicationScheme;
            });

        authentication.AddIdentityCookies();
        authentication.AddBearerToken(IdentityConstants.BearerScheme);

        builder.Services.AddAuthorizationBuilder();

        builder.Services
            .AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<int>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders()
            .AddApiEndpoints();

        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddTransient<IIdentityService, IdentityService>();
    }
}
