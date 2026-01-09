using System.Collections.Generic;

namespace Socs.Cms.Research.Fixture;

public class CmsFixtureOptions
{
    public List<string> WidgetNames { get; set; }
    
    public CmsFixtureOptions()
    {
        WidgetNames = new List<string>();
    }
    
    public void AddWidget(string name)
    {
        if (WidgetNames.Contains(name))
        {
            throw new FixtureOptionWidgetNameCannotBeSameException(name);
        }
        
        WidgetNames.Add(name);
    }
}