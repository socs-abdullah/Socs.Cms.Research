namespace Socs.Cms.Research.Permissions;

public static class ResearchPermissions
{
    public const string GroupName = "Research";

    public static class Dashboard
    {
        public const string DashboardGroup = GroupName + ".Dashboard";
        public const string Host = DashboardGroup + ".Host";
        public const string Tenant = DashboardGroup + ".Tenant";
    }

    
    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";

    public static class Gallery
    {
        public const string Root = GroupName + ".Gallery";
        public const string Admin = Root + ".Admin";
        public const string Create = Root + ".Create";
        public const string Update = Root + ".Update";
        public const string Delete = Root + ".Delete";
    }
    
    public static class GalleryImage
    {
        public const string Root = GroupName + ".GalleryImage";
        public const string Admin = Root + ".Admin";
        public const string Create = Root + ".Create";
        public const string Update = Root + ".Update";
        public const string Delete = Root + ".Delete";
    }

    public static class Fixture
    {
        public const string Root = GroupName + ".Fixtures";
        public const string Admin = Root + ".Admin";
        public const string Create = Root + ".Create";
        public const string Update = Root + ".Update";
        public const string Delete = Root + ".Delete";
    }
}
