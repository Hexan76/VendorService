namespace Service.Template.Domain;

public static class VendorServiceDbProperties
{
    public static string DbTablePrefix { get; set; } = "Service";

    public static string? DbSchema { get; set; } = null;

    public const string ConnectionStringName = "Write";
}
