namespace SmartMenu.Shared.Persistence;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string CatalogDatabase { get; set; } = "smartmenu_catalog";
    public string OrderingDatabase { get; set; } = "smartmenu_ordering";
}
