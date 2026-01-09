using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Socs.Cms.Research.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Socs.Cms.Research.Gallery;

public class EfCoreGalleryRepository(IDbContextProvider<ResearchDbContext> dbContextProvider)
: EfCoreRepository<ResearchDbContext, Gallery, Guid>(dbContextProvider), IGalleryRepository
{
    public async Task<Gallery> CreateAsync(string title, string description)
    {
        var entity = new Gallery(Guid.NewGuid(), title, description);
        return await InsertAsync(entity);
    }
}