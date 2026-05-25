using Framework.BuildingBlock.HttpApi;

namespace VendorService.Host;

public class SwaggerDefinitions
{
    public static SwaggerModuleOptions[] GetSwaggerModules()
    {
        return
        [
            new SwaggerModuleOptions
            {
                DocumentName = "VendorService Api",
                Title = "VendorService Api",
                Version = "Version 1.0.0",
                EndpointFilter = ep =>
                    ep.Routes.Any(c => c.Contains("/VendorService", StringComparison.OrdinalIgnoreCase)),
                ExcludeNonFastEndpoints = true,
                Headers = new List<SwaggerHeaderOption>
                {
                    //new SwaggerHeaderOption
                    //{
                    //    Name = "__Tenant",
                    //    Description = "Multi-tenant identifier",
                    //    Required = true
                    //},
                    new SwaggerHeaderOption
                    {
                        Name = "Accept-Language",
                        Description = "Culture Identifier",
                        Required = false
                    }
                }
            },

        ];
    }

}
