using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Socs.Cms.Research.Galleries.Dtos;
using Socs.Cms.Research.Gallery;
using Socs.Cms.Research.GalleryImages.Dtos;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Socs.Cms.Research.Galleries;

public class GalleryAppService(IGalleryRepository galleryRepository) : ApplicationService, IGalleryAppService
{
    public async Task<GalleryDto> CreateAsync(CreateUpdateGalleryDto input)
    {
        var createdGallery = await galleryRepository.CreateAsync(input.Title, input.Description);
        return ObjectMapper.Map<Gallery.Gallery, GalleryDto>(createdGallery);
    }

    public Task<GalleryDto> GetByIdAsync(Guid id)
    {
        var gallery =  galleryRepository.GetAsync(id);
        return Task.FromResult(ObjectMapper.Map<Gallery.Gallery, GalleryDto>(gallery.Result));
    }

    public async Task<PagedResultDto<GalleryDto>> GetAllAsync()
    {
        var galleries = await galleryRepository.GetListAsync();
        var objectDtos = ObjectMapper.Map<IList<Gallery.Gallery>, IList<GalleryDto>>(galleries);
        var totalCount = await galleryRepository.GetCountAsync();
        return new PagedResultDto<GalleryDto>()
        {
            TotalCount = totalCount,
            Items = objectDtos.ToList()
        };
    }
}