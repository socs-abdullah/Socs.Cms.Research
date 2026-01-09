using System.Threading.Tasks;
using Socs.Cms.Research.Localization;
using Socs.Cms.Research.Permissions;
using Socs.Cms.Research.MultiTenancy;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.UI.Navigation;
using Volo.Abp.LanguageManagement.Navigation;
using Volo.Abp.TextTemplateManagement.Web.Navigation;
using Volo.CmsKit.Pro.Admin.Web.Menus;
using Volo.Saas.Host.Navigation;

namespace Socs.Cms.Research.Web.Menus;

public class ResearchMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private static Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<ResearchResource>();

        //Home
        context.Menu.AddItem(
            new ApplicationMenuItem(
                ResearchMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fa fa-home",
                order: 1
            )
        );

        //HostDashboard
        context.Menu.AddItem(
            new ApplicationMenuItem(
                ResearchMenus.HostDashboard,
                l["Menu:Dashboard"],
                "~/HostDashboard",
                icon: "fa fa-line-chart",
                order: 2
            ).RequirePermissions(ResearchPermissions.Dashboard.Host)
        );

        //TenantDashboard
        context.Menu.AddItem(
            new ApplicationMenuItem(
                ResearchMenus.TenantDashboard,
                l["Menu:Dashboard"],
                "~/Dashboard",
                icon: "fa fa-line-chart",
                order: 2
            ).RequirePermissions(ResearchPermissions.Dashboard.Tenant)
        );

        //Saas
        context.Menu.SetSubItemOrder(SaasHostMenuNames.GroupName, 3);
    
        //CMS
        var cmsGroup = context.Menu.GetMenuItem(CmsKitProAdminMenus.GroupName);
        
        //CMS->Galleries
        cmsGroup?.AddItem(new ApplicationMenuItem(
            name: ResearchMenus.Gallery.GalleryMenus,
            displayName: "Galleries",
            url: "/CmsKit/Gallery/Index",
            icon: "fa-solid fa-photo-film",
            order: 900
        )).RequirePermissions(ResearchPermissions.Gallery.Admin);
        
        //CMS->Image Gallery
        cmsGroup?.AddItem(new ApplicationMenuItem(
            name: ResearchMenus.GalleryImage.ImageMenus,
            displayName: "Image Gallery",
            url: "/CmsKit/GalleryImage/Index",
            icon: "fa-solid fa-images",
            order: 1000
        )).RequirePermissions(ResearchPermissions.GalleryImage.Admin);
        
        //CMS -> Fixtures
        cmsGroup?.AddItem(new ApplicationMenuItem(
            name: ResearchMenus.Fixture.FixtureMenus,
            displayName: "Fixtures",
            url: "/CmsKit/Fixture/Index",
            icon: "fa-solid fa-basketball",
            order: 1100
            )).RequirePermissions(ResearchPermissions.Fixture.Admin);
        
        context.Menu.SetSubItemOrder(CmsKitProAdminMenus.GroupName, 4);

        //Administration
        var administration = context.Menu.GetAdministration();
        administration.Order = 6;

        //Administration->Identity
        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 2);

        //Administration->Language Management
        administration.SetSubItemOrder(LanguageManagementMenuNames.GroupName, 4);

        //Administration->Text Template Management
        administration.SetSubItemOrder(TextTemplateManagementMainMenuNames.GroupName, 5);

        //Administration->Settings
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 7);
        
        return Task.CompletedTask;
    }
}
