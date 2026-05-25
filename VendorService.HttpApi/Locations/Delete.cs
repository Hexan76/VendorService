using Framework.BuildingBlock.Application.Contracts;
using Framework.BuildingBlock.HttpApi;
using Microsoft.AspNetCore.Http;
using Service.Template.Constants;

namespace Service.Template.Locations;

public class Delete : BaseEndpoint<DeleteLocationRequest,BaseResponse>
{
    public override void Configure()
    {
        Verbs(Http.DELETE);
        Routes(VendorServiceApiRoutes.LocationRoutes.Delete);
        Tags([VendorServiceApiTags.Locations]);
        Options(c => c.WithTags([VendorServiceApiTags.Locations]));
        //Policies();
        //Permissions();
        AllowAnonymous();
    }
}
