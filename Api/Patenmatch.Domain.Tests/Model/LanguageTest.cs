using Patenmatch.Domain.Model;
using Xunit;

namespace Patenmatch.Domain.Tests.Model;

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

    [Theory]
    [InlineData(Language.English, "en")]
    [InlineData(Language.German, "de")]
    public void ShouldConvertToLanguageCode(Language language, string code)
    {
        Assert.Equal(code, LanguageHelpers.ToCode(language));
    }
}
