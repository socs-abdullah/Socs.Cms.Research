using Socs.Cms.Research.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Socs.Cms.Research.Permissions;

public class ResearchPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ResearchPermissions.GroupName);

        myGroup.AddPermission(ResearchPermissions.Dashboard.Host, L("Permission:Dashboard"), MultiTenancySides.Host);
        myGroup.AddPermission(ResearchPermissions.Dashboard.Tenant, L("Permission:Dashboard"), MultiTenancySides.Tenant);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(ResearchPermissions.MyPermission1, L("Permission:MyPermission1"));
        
        // Gallery permissions
        myGroup.AddPermission(ResearchPermissions.Gallery.Admin, L("Permission:Gallery:Admin"));
        myGroup.AddPermission(ResearchPermissions.Gallery.Create, L("Permission:Gallery:Create"));
        myGroup.AddPermission(ResearchPermissions.Gallery.Update, L("Permission:Gallery:Update"));
        myGroup.AddPermission(ResearchPermissions.Gallery.Delete, L("Permission:Gallery:Delete"));
        
        // Gallery images permissions
        myGroup.AddPermission(ResearchPermissions.GalleryImage.Admin, L("Permission:GalleryImage:Admin"));
        myGroup.AddPermission(ResearchPermissions.GalleryImage.Create, L("Permission:GalleryImage:Create"));
        myGroup.AddPermission(ResearchPermissions.GalleryImage.Update, L("Permission:GalleryImage:Update"));
        myGroup.AddPermission(ResearchPermissions.GalleryImage.Delete, L("Permission:GalleryImage:Delete"));
        
        // Fixture permissions
        myGroup.AddPermission(ResearchPermissions.Fixture.Admin, L("Permission:Fixture:Admin"));
        myGroup.AddPermission(ResearchPermissions.Fixture.Create, L("Permission:Fixture:Create"));
        myGroup.AddPermission(ResearchPermissions.Fixture.Update, L("Permission:Fixture:Update"));
        myGroup.AddPermission(ResearchPermissions.Fixture.Delete, L("Permission:Fixture:Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ResearchResource>(name);
    }
}
