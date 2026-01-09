using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Socs.Cms.Research.GalleryImage;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.CmsKit.Comments;
using Volo.CmsKit.Reactions;

namespace Socs.Cms.Research.Gallery;

public class GalleryManager(
    IGalleryImageRepository galleryImageRepository,
    IRepository<Comment> commentRepository,
    IRepository<UserReaction> userReactionRepository) : DomainService
{
    public async Task<List<GalleryImageWithBasicDetails>> GetImageWithBasicDetailsAsync(Guid galleryId)
    {
        var imageQuery = await galleryImageRepository.GetQueryableAsync();
        var commentQuery = await commentRepository.GetQueryableAsync();
        var reactionQuery = await userReactionRepository.GetQueryableAsync();
        var images = imageQuery.Where(g => g.GalleryId == galleryId).ToList();

        List<GalleryImageWithBasicDetails> result = [];
        // Load comments
        foreach (var image in images)
        {
            var commentsForImage = commentQuery.Where(c =>
                    c.EntityType == GalleryImageConsts.ImageGalleryEntityType && c.EntityId == image.Id.ToString())
                .ToList();

            var reactions = reactionQuery.Where(r =>
                    r.EntityType == GalleryImageConsts.ImageGalleryEntityType && r.EntityId == image.Id.ToString())
                .ToList();

            result.Add(new GalleryImageWithBasicDetails
            {
                Image = image,
                Comments = commentsForImage.Count,
                Reactions = reactions.Count
            });
        }

        return result;
    }

    // public async Task<GalleryImageWithDetails> GetImageWithDetailsAsync(Guid imageId)
    // {
    //     var commentQuery = await commentRepository.GetQueryableAsync();
    //     var reactionQuery = await userReactionRepository.GetQueryableAsync();
    //     var image = await galleryImageRepository.GetAsync(imageId);
    //
    //     var commentsForImage = commentQuery.Where(c =>
    //         c.EntityType == GalleryImageConsts.ImageGalleryEntityType && c.EntityId == image.Id.ToString()).ToList();
    //
    //     var reactionsForImage = reactionQuery.Where(r =>
    //         r.EntityType == GalleryImageConsts.ImageGalleryEntityType && r.EntityId == image.Id.ToString()).ToList();
    //
    //     var result = new GalleryImageWithDetails
    //     {
    //         Image = image,
    //         Comments = commentsForImage,
    //         Reactions = reactionsForImage
    //     };
    //
    //     return result;
    // }
}