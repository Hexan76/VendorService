using Framework.BuildingBlock.Application.Contracts;
using Service.Template.Domain.Shared;
using Volo.Abp.Modularity;

namespace Service.Template.Application.Contracts;

[DependsOn(
    typeof(VendorServiceDomainSharedModule),
    typeof(BuildingBlockApplicationContractsModule)
    )]
public class VendorServiceApplicationContractsModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {

    }
}
