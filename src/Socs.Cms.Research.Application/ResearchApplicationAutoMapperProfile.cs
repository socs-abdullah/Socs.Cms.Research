using AutoMapper;
using Socs.Cms.Research.Fixtures.Dtos;
using Socs.Cms.Research.Galleries.Dtos;
using Socs.Cms.Research.GalleryImages.Dtos;
using Socs.Cms.Research.ImageGallery.Dtos;
using Volo.Abp.AutoMapper;

namespace Socs.Cms.Research;

public class ResearchApplicationAutoMapperProfile : Profile
{
    public ResearchApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
        CreateMap<Gallery.GalleryImage, GalleryImageDto>();
        CreateMap<Gallery.GalleryImage, GalleryImageWithDetailsDto>();
        CreateMap<Gallery.Gallery, GalleryDto>();
        CreateMap<Fixture.Fixture, FixtureDto>();
    }
}
