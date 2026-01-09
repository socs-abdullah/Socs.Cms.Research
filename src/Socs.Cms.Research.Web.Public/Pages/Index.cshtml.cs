using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace Socs.Cms.Research.Web.Public.Pages;

public class IndexModel : ResearchPublicPageModel
{
    public void OnGet()
    {

    }

    public async Task OnPostLoginAsync()
    {
        await HttpContext.ChallengeAsync("oidc");
    }
}
