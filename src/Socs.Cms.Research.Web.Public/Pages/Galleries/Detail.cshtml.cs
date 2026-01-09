using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Socs.Cms.Research.GalleryImages;
using Socs.Cms.Research.GalleryImages.Dtos;
using Socs.Cms.Research.ImageGallery;

namespace Socs.Cms.Research.Web.Public.Pages;

public class Detail(IGalleryImageAppService galleryImageAppService) : ResearchPublicPageModel
{
    public GalleryImageDto Image { get; set; }
    public async Task OnGetAsync(Guid galleryId, Guid imageId)
    {
        Image = await galleryImageAppService.GetAsync(imageId);
    }
}