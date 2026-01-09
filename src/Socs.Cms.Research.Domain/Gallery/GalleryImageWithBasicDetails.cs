using System;
using System.Collections.Generic;
using Volo.CmsKit.Comments;
using Volo.CmsKit.Reactions;

namespace Socs.Cms.Research.Gallery;

public class GalleryImageWithBasicDetails
{
    public GalleryImage Image { get; set; }
    public int Comments { get; set; }
    public int Reactions { get; set; }
}