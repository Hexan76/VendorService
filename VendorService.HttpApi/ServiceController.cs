using Template.Service.Domain.Shared;
using Volo.Abp.AspNetCore.Mvc;

namespace Service.Template.HttpApi;

public abstract class VendorServiceController : AbpControllerBase
{
    protected VendorServiceController()
    {
        LocalizationResource = typeof(VendorServiceResource);
    }
}
