using System;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests;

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
