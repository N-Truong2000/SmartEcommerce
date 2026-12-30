namespace SmartEcommerce.AppHost.Extensions;

internal static class CmsExtensions
{
    public static IResourceBuilder<DotnetProjectResource> AddCmsService(this IDistributedApplicationBuilder builder,
                                                                        SqlServerResources sqlServer)
    {
        return builder.AddDotnetProject("cms", "../../../cms/SmartEcommerce.Cms/SmartEcommerce.Cms.csproj")
            .WithReference(sqlServer.UmbracoDb, "umbracoDbDSN")
            .WaitFor(sqlServer.UmbracoDb);
    }
}
