using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Socs.Cms.Research.Galleries;
using Socs.Cms.Research.GalleryImages;
using Socs.Cms.Research.ImageGallery;
using Socs.Cms.Research.ImageGallery.Dtos;
using Socs.Cms.Research.Permissions;

namespace Socs.Cms.Research.Web.Pages.CmsKit.GalleryImage;

[Authorize(ResearchPermissions.GalleryImage.Create)]
public class CreateModal(IGalleryAppService galleryAppService, IGalleryImageAppService galleryImageAppService)
    : PageModel
{
    [BindProperty] public CreateUpdateGalleryImageDto Image { get; set; }

    public List<SelectListItem> Galleries { get; set; } = [];

    public async Task OnGetAsync()
    {
        var galleries = await galleryAppService.GetAllAsync();
        
        Galleries = galleries.Items.Select(g => new SelectListItem
        {
            Value = g.Id.ToString(),
            Text = g.Title
        }).ToList();
    }

    public async Task OnPostAsync()
    {
        await galleryImageAppService.CreateAsync(Image);
    }
}