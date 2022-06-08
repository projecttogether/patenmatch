using Xunit;

namespace BuddyBackendApi.DomainModel.Tests;

public class LanguageTest
{
    [Theory]
    [InlineData("de", Language.German)]
    [InlineData("en", Language.English)]
    [InlineData("unknown-foo", Language.English)]
    public void ShouldParseCorrectLanguageFromCode(string code, Language language)
    {
        Assert.Equal(language, LanguageHelpers.ParseFromCode(code));
    }
}
