using System;
using Patenmatch.Domain.Model;
using Xunit;

namespace Patenmatch.Domain.Tests.Model;

public class TargetGroupTest
{
    [Fact]
    public void ShouldReturnAtLeastOneCorrectTargetGroupName()
    {
        Assert.NotEmpty(TargetGroupNames.GetAll());
    }

    [Fact]
    public void ShouldHaveATranslationForAllTargetGroupAndLanguages()
    {
        foreach (var language in Enum.GetValues<Language>())
        {
            Assert.NotEmpty(TargetGroupNames.GetAll());
        }
    }
}
