using System;
using Xunit;

namespace BuddyBackendApi.DomainModel.Tests;

public class PurposeTest
{
    private const Purpose CheckedPurpose = Purpose.Families;
    private const string ExpectedPurposeName = "Familien";

    [Fact]
    public void ShouldReturnCorrectPurposeName()
    {
        Assert.Equal(ExpectedPurposeName, PurposeNames.Get(CheckedPurpose, Language.German));
    }

    [Fact]
    public void ShouldReturnAtLeastOneCorrectPurposeName()
    {
        Assert.Contains((Purpose.Families, ExpectedPurposeName), PurposeNames.GetAll(Language.German));
    }

    [Fact]
    public void ShouldHaveATranslationForAllPurposesAndLanguages()
    {
        foreach (var language in Enum.GetValues<Language>())
        {
            Assert.NotEmpty(PurposeNames.GetAll(language));
        }
    }
}
