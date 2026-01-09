namespace Socs.Cms.Research.Web.Menus;

public class ResearchMenus
{
    private const string Prefix = "Research";

    public const string Home = Prefix + ".Home";

    public const string HostDashboard = Prefix + ".HostDashboard";
    
    public const string TenantDashboard = Prefix + ".TenantDashboard";

    public static class Gallery
    {
        public const string GalleryMenus = Prefix + ".Galleries";
    }
    public static class GalleryImage
    {
        public const string ImageMenus = Prefix + ".GalleryImages";
    }

    public static class Fixture
    {
        public const string FixtureMenus = Prefix + ".Fixtures";
    }
}
