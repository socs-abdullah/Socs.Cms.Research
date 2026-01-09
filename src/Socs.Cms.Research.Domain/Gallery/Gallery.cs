using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Socs.Cms.Research.Gallery;

public class Gallery : CreationAuditedAggregateRoot<Guid>
{
    public string Title { get; set; }
    public string Description { get; set; }
    public virtual ICollection<GalleryImage> Images { get; private set; } = new List<GalleryImage>();
    
    protected Gallery()
    {
    }

    public Gallery(Guid id, [NotNull] string title, string description = null) : base(id)
    {
        Title = Check.NotNullOrWhiteSpace(title, nameof(title));
        Description = description;
    }
    
    public GalleryImage AddImage(Guid imageId, Guid mediaId, [NotNull] string description)
    {
        var img = new GalleryImage(imageId, Id, mediaId, description);
        Images.Add(img);
        return img;
    }

    public void RemoveImage(Guid imageId)
    {
        var img = Images.FirstOrDefault(i => i.Id == imageId);
        if (img != null)
        {
            Images.Remove(img);
        }
    }

    public void Update(string title, string description)
    {
        Title = Check.NotNullOrWhiteSpace(title, nameof(title));
        Description = description;
    }
}