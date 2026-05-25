using Framework.BuildingBlock.HttpApi;
using Microsoft.Extensions.DependencyInjection;
using Service.Template.Application.Contracts;
using Volo.Abp.Modularity;

namespace Service.Template.HttpApi;

[DependsOn(
    typeof(VendorServiceApplicationContractsModule),
    typeof(BuildingBlockHttpApiModule))]
public class VendorServiceHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(VendorServiceHttpApiModule).Assembly);
        });
    }

}
