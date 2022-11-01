using BuddyBackendApi.DomainModel;
using BuddyBackendApi.Infrastructure.I18n.Services;
using Xunit;

namespace BuddyBackendApi.Infrastructure.I18n.Tests.Services;

public class I18NServiceTest
{
    private I18NService NewI18NService()
    {
        return new I18NService();
    }

    [Fact]
    public void ShouldTranslateStringToCorrectTargetLanguageNoArgs()
    {
        // Given a i18n service and a string id that is translated
        var i18NService = NewI18NService();
        var stringId = "target_group.family.name";

        // When it is translated to English
        var textEnglish = i18NService.Translate(stringId, Language.English, null);
        // Then it should be an English text
        Assert.Equal("Family", textEnglish);

        // And when it is translated to German
        var textGerman = i18NService.Translate(stringId, Language.German, null);
        // Then it should be German
        Assert.Equal("Familie", textGerman);
    }

    [Fact]
    public void ShouldTranslateStringToCorrectTargetLanguageWithArgs()
    {
        // Given a i18n service and a string id with placeholders that is translated
        var i18NService = NewI18NService();
        var stringId = "email.address_user";

        // When it is translated to English
        var text = i18NService.Translate(stringId, Language.English,
            new { first_name = "Max", last_name = "Mustermann" });

        // Then the text should have the placeholder values it in
        Assert.Contains("Max", text);
        Assert.Contains("Mustermann", text);
    }

    [Fact]
    public void ShouldFallbackToEnglishIfNotExistsInTargetLanguage()
    {
        // Given a i18n service and a string id that is translated
        var i18NService = NewI18NService();
        var stringId = "target_group.family.name";

        // When it is translated to a language that doesn't exist
        var text = i18NService.Translate(stringId, "not_existing", null);

        // Then the translation should be English
        Assert.Equal("Family", text);
    }
}
