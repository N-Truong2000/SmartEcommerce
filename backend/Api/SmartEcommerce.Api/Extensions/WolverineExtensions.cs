namespace SmartEcommerce.Api.Extensions;

internal static class WolverineExtensions
{
    public static WebApplicationBuilder AddWolverineMessaging(this WebApplicationBuilder builder)
    {
        builder.Host.UseWolverine(options =>
        {
            options.CodeGeneration.TypeLoadMode = TypeLoadMode.Dynamic;
            options.ServiceLocationPolicy = ServiceLocationPolicy.AlwaysAllowed;
            options.Discovery.IncludeAssembly(typeof(SmartEcommerce.Modules.Auth.Application.DependencyInjection).Assembly);
            options.Discovery.IncludeAssembly(typeof(SmartEcommerce.Modules.Products.Application.DependencyInjection).Assembly);
            options.Discovery.IncludeAssembly(typeof(SmartEcommerce.Modules.Users.Application.DependencyInjection).Assembly);

            var postgresConnection = builder.Configuration.GetConnectionString("smartecommercedb")
                ?? builder.Configuration.GetConnectionString("DefaultConnection");

            if (postgresConnection.IsNotNullOrWhiteSpace())
            {
                if (builder.Environment.IsDevelopment())
                {
                    options.AutoBuildMessageStorageOnStartup = AutoCreate.CreateOrUpdate;
                }

                options.PersistMessagesWithPostgresql(postgresConnection, schemaName: "wolverine");
                options.UseEntityFrameworkCoreTransactions();
                options.Policies.UseDurableLocalQueues();
                options.Policies.UseDurableOutboxOnAllSendingEndpoints();
            }
        });

        return builder;
    }
}
