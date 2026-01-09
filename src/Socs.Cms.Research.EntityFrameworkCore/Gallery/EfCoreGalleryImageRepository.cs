using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Socs.Cms.Research.EntityFrameworkCore;
using Socs.Cms.Research.GalleryImage;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Socs.Cms.Research.Gallery;

public class EfCoreGalleryImageRepository(
    IDbContextProvider<ResearchDbContext> dbContextProvider)
    : EfCoreRepository<ResearchDbContext, GalleryImage, Guid>(dbContextProvider), IGalleryImageRepository
{
    public async Task<GalleryImage> CreateAsync(Guid galleryId, Guid coverImageMediaId, string description)
    {
        var entity = new GalleryImage(Guid.NewGuid(), galleryId, coverImageMediaId, description);
        await InsertAsync(entity);
        return entity;
    }

    public async Task<List<GalleryImage>> GetListWithDetailsAsync()
    {
        var dbSet = await GetDbSetAsync();
        var images = dbSet.ToList();
        return images;
    }
}