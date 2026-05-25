using Framework.BuildingBlock.HttpApi;
using Microsoft.AspNetCore.Http;
using Service.Template.Constants;

namespace Service.Template.Locations;

public class Paginated : BaseEndpoint<PaginatedLocationRequest, PaginatedLocationResponse>
{
    public override void Configure()
    {
        Verbs(Http.POST);
        Routes(VendorServiceApiRoutes.LocationRoutes.GetPaginated);
        Tags([VendorServiceApiTags.Locations]);
        Options(c => c.WithTags([VendorServiceApiTags.Locations]));
        //Policies();
        //Permissions();
        AllowAnonymous();
    }
}
