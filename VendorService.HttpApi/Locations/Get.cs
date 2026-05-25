using Framework.BuildingBlock.HttpApi;
using Microsoft.AspNetCore.Http;
using Service.Template.Constants;
using Service.Template.Location;

namespace Service.Template.Locations;

public class Get : BaseEndpoint<GetLocationRequest, LocationModel>
{
    public override void Configure()
    {
        Verbs(Http.GET);
        Routes(VendorServiceApiRoutes.LocationRoutes.Default);
        Tags([VendorServiceApiTags.Locations]);
        Options(c => c.WithTags([VendorServiceApiTags.Locations]));
        //Policies();
        //Permissions();
        AllowAnonymous();
    }
}
