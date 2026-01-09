using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Socs.Cms.Research.Permissions;

namespace Socs.Cms.Research.Web.Pages.CmsKit.GalleryImage;

[Authorize(ResearchPermissions.GalleryImage.Admin)]
public class Index : PageModel
{
    public void OnGet()
    {
        
    }
}