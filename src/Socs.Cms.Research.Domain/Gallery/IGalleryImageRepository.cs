using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Socs.Cms.Research.GalleryImage;

public interface IGalleryImageRepository : IRepository<Gallery.GalleryImage, Guid>
{
    Task<Gallery.GalleryImage> CreateAsync(Guid galleryId, Guid coverImageMediaId, string description);
    Task<List<Gallery.GalleryImage>> GetListWithDetailsAsync();
}
