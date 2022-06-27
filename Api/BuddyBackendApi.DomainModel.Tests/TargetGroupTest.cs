using System;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests;

public class TargetGroupTest
{
    private const TargetGroup CheckedTargetGroup = TargetGroup.Families;
    private const string ExpectedTargetGroupName = "Familien";

    [Fact]
    public void ShouldReturnCorrectTargetGroupName()
    {
        Assert.Equal(ExpectedTargetGroupName, TargetGroupNames.Get(CheckedTargetGroup, Language.German));
    }

    [Fact]
    public void ShouldReturnAtLeastOneCorrectTargetGroupName()
    {
        Assert.Contains((TargetGroup.Families, ExpectedTargetGroupName), TargetGroupNames.GetAll(Language.German));
    }

    [Fact]
    public void ShouldHaveATranslationForAllTargetGroupAndLanguages()
    {
        foreach (var language in Enum.GetValues<Language>())
        {
            Assert.NotEmpty(TargetGroupNames.GetAll(language));
        }
    }
}
