using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Socs.Cms.Research.Galleries;
using Socs.Cms.Research.Galleries.Dtos;

namespace Socs.Cms.Research.Web.Pages.CmsKit.Gallery;

public class CreateModal(IGalleryAppService galleryAppService) : PageModel
{
    [BindProperty]
    public CreateUpdateGalleryDto Gallery { get; set; }
    
    public void OnGet()
    {
    }

    public async Task OnPostAsync()
    {
        await galleryAppService.CreateAsync(Gallery);
    }
}