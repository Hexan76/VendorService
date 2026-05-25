using Service.Template.Domain.Shared;
using Template.Service.Domain.Shared;
using Volo.Abp.Application.Services;

namespace Service.Template.Application;

public abstract class VendorServiceAppService : ApplicationService
{
    protected VendorServiceAppService()
    {
        LocalizationResource = typeof(VendorServiceResource);
        ObjectMapperContext = typeof(VendorServiceApplicationModule);
    }
}
