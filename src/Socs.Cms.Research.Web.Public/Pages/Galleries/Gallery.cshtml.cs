using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Socs.Cms.Research.GalleryImages;
using Socs.Cms.Research.ImageGallery;
using Socs.Cms.Research.ImageGallery.Dtos;

namespace Socs.Cms.Research.Web.Public.Pages;

public class Gallery(IGalleryImageAppService galleryImageAppService) : ResearchPublicPageModel
{
    public List<GalleryImageWithDetailsDto> Images { get; set; } = [];
    public Guid GalleryId { get; set; }
    public async Task OnGetAsync(Guid galleryId)
    {
        GalleryId = galleryId;
        Images = await galleryImageAppService.GetDetailsListByGalleryIdAsync(galleryId);
    }
}