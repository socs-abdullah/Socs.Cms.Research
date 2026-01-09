using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Socs.Cms.Research.Permissions;

namespace Socs.Cms.Research.Web.Pages.CmsKit.Fixture;

[Authorize(ResearchPermissions.Fixture.Admin)]
public class Index : PageModel
{
    public void OnGet()
    {
        
    }
}