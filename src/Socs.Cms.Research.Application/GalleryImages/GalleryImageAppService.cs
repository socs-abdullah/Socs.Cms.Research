using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Socs.Cms.Research.Gallery;
using Socs.Cms.Research.GalleryImage;
using Socs.Cms.Research.GalleryImages.Dtos;
using Socs.Cms.Research.ImageGallery;
using Socs.Cms.Research.ImageGallery.Dtos;
using Socs.Cms.Research.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Socs.Cms.Research.GalleryImages;

public class GalleryImageAppService(IGalleryImageRepository galleryImageRepository, GalleryManager galleryManager)
    : ApplicationService, IGalleryImageAppService
{
    [Authorize(ResearchPermissions.GalleryImage.Create)]
    public async Task<GalleryImageDto> CreateAsync(CreateUpdateGalleryImageDto input)
    {
        var createdImage = await galleryImageRepository.CreateAsync(input.GalleryId, input.CoverImageMediaId, input.Description);
        return ObjectMapper.Map<Gallery.GalleryImage, GalleryImageDto>(createdImage);
    }

    public async Task<GalleryImageDto> GetAsync(Guid id)
    {
        var image = await galleryImageRepository.GetAsync(id);
        return ObjectMapper.Map<Gallery.GalleryImage, GalleryImageDto>(image);
    }

    // [Authorize(ResearchPermissions.GalleryImage.Admin)]
    public async Task<PagedResultDto<GalleryImageDto>> GetAllAsync()
    {
        var images = await galleryImageRepository.GetListAsync();
        var objectDtos = ObjectMapper.Map<List<Gallery.GalleryImage>, List<GalleryImageDto>>(images);
        var totalCount = await galleryImageRepository.GetCountAsync();
        return new PagedResultDto<GalleryImageDto>()
        {
            TotalCount = totalCount,
            Items = objectDtos
        };
    }

    // [Authorize(ResearchPermissions.GalleryImage.Admin)]
    public async Task<List<GalleryImageWithDetailsDto>> GetDetailedListAsync()
    {
        var images = await galleryImageRepository.GetListWithDetailsAsync();
        
        
        return ObjectMapper.Map<List<Gallery.GalleryImage>, List<GalleryImageWithDetailsDto>>(images);
    }

    public async Task<List<GalleryImageWithDetailsDto>> GetDetailsListByGalleryIdAsync(Guid galleryId)
    {
        var imagesWithDetails = await galleryManager.GetImageWithBasicDetailsAsync(galleryId);
        return imagesWithDetails.Select(x => new GalleryImageWithDetailsDto
        {
            Id = x.Image.Id,
            Description = x.Image.Description,
            CoverImageMediaId = x.Image.CoverImageMediaId,
            CommentCount = x.Comments,
            LikeCount = x.Reactions
        }).ToList();
    }
    
}