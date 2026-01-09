using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Socs.Cms.Research.GalleryImages.Dtos;
using Socs.Cms.Research.ImageGallery.Dtos;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Socs.Cms.Research.GalleryImages;

public interface IGalleryImageAppService : IApplicationService
{
    Task<GalleryImageDto> CreateAsync(CreateUpdateGalleryImageDto input);
    Task<GalleryImageDto> GetAsync(Guid id);
    Task<PagedResultDto<GalleryImageDto>> GetAllAsync();
    Task<List<GalleryImageWithDetailsDto>> GetDetailedListAsync();
    Task<List<GalleryImageWithDetailsDto>> GetDetailsListByGalleryIdAsync(Guid galleryId);

}