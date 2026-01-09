using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Socs.Cms.Research.Galleries;
using Socs.Cms.Research.Galleries.Dtos;

namespace Socs.Cms.Research.Web.Public.Pages;

public class Galleries(IGalleryAppService galleryAppService) : PageModel
{
    public IReadOnlyList<GalleryDto> AvailableGalleries { get; set; } = [];
    public async Task OnGetAsync()
    {
        var galleries = await galleryAppService.GetAllAsync();
        AvailableGalleries = galleries.Items;
    }
}