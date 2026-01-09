using Volo.Abp;

namespace Socs.Cms.Research.Fixture;

public class FixtureOptionWidgetNameCannotBeSameException : BusinessException
{
    public FixtureOptionWidgetNameCannotBeSameException(string name)
        : base(ResearchDomainErrorCodes.Fixture.PollOptionWidgetNameCannotBeSame)
    {
        WithData(nameof(name), name);
    }
}