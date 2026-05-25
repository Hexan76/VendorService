using Service.Template.Location;

namespace Service.Template.Constants;

public class VendorServiceApiRoutes
{
    public const string Prefix = "api";
    public const string Application = $"{Prefix}/VendorService";

    public static LocationRoutes LocationRoutes = new(Application, VendorServiceApiTags.Locations);
}
