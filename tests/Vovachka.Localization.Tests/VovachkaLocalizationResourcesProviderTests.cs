using Sanet.Localization;

namespace Sanet.Vovachka.Localization.Tests;

public class VovachkaLocalizationResourcesProviderTests
{
    [Fact]
    public void GetAvailableLanguages_ReportsBelarusianDefaultAndEnglish()
    {
        var sut = CreateProvider();

        var languages = sut.GetAvailableLanguages();

        languages.Count.ShouldBe(2);
        var defaultLanguage = languages.Single(language => language.IsDefault);
        defaultLanguage.Code.ShouldBe(LocalizationResourcesAnchor.DefaultLanguageCode);
        defaultLanguage.Name.ShouldBe("Беларуская");
        languages.ShouldContain(language =>
            language.Code == LocalizationResourcesAnchor.EnglishLanguageCode &&
            !language.IsDefault &&
            language.Name == "English");
    }

    [Fact]
    public void LocalizationService_DefaultsToBelarusian_AndSwitchesToEnglishImmediately()
    {
        var sut = new LocalizationService(CreateProvider());

        sut.ActiveLanguage.Code.ShouldBe(LocalizationResourcesAnchor.DefaultLanguageCode);
        sut.GetString("hall.close-wardrobe-first").ShouldBe("Трэба спачатку зачыніць шафу");
        sut.SetActiveLanguage(LocalizationResourcesAnchor.EnglishLanguageCode);
        sut.ActiveLanguage.Code.ShouldBe(LocalizationResourcesAnchor.EnglishLanguageCode);
        sut.GetString("hall.close-wardrobe-first").ShouldBe("I need to close the wardrobe first.");
    }

    [Fact]
    public void GetStrings_DefaultLanguage_PreservesExactLegacyFrXLetter()
    {
        const string expected =
            "\tДарагі Вовачка.\r\n" +
            "\tНапісаць табе нас вымусіла вялікая бяда, \r\n" +
            "што здарылася з намі. Ты, напэўна, памятаеш \r\n" +
            "бекішаву сучку, дык вось гэта нахабная скаціна \r\n" +
            "саўсім здурэла: бегае па двары, разрывае на \r\n" +
            "кавалкі курэй ды іншую жывёліну. Мы не выходзім \r\n" +
            "з хаты: баімся, што з'есць.\r\n" +
            "\tТэрмінова прыязджай ў Вароні і ЗАБІ \r\n" +
            "ГЭТУЮ СУКУ.\r\n" +
            "\tДзед і баба.\r\n";
        var sut = CreateProvider();
        var defaultLanguage = sut.GetAvailableLanguages().Single(language => language.IsDefault);

        var strings = sut.GetStrings(defaultLanguage);

        strings["document.grandfather-letter"].ShouldBe(expected);
    }

    [Fact]
    public void GetStrings_DefaultLanguage_PreservesLegacySamplesExactly()
    {
        var sut = CreateProvider();
        var defaultLanguage = sut.GetAvailableLanguages().Single(language => language.IsDefault);

        var strings = sut.GetStrings(defaultLanguage);

        strings["self.look"].ShouldBe("Гэта ж Я!");
        strings["hall.close-wardrobe-first"].ShouldBe("Трэба спачатку зачыніць шафу");
        strings["item.hammer.name"].ShouldBe("Mалаток");
        strings["item.pencil.name"].ShouldBe("Сашкаў аловак");
        strings["bedroom.pencil.look"].ShouldBe("Аловак заваліўся за стол");
        strings["bedroom.pencil.need-bag"].ShouldBe("Можа і спатрэбіцца, але ў руках я яго насіць не буду");
        strings["bedroom.book.drawn"].ShouldBe("Я намаляваў Сашку у яго ж кніжцы, гы-гы-гы");
        strings["bedroom.book.draw-already"].ShouldBe("Хопіць займацца ерундой");
        strings["ui.mainmenu.new-game"].ShouldBe("Новая Гульня");
    }

    private static VovachkaLocalizationResourcesProvider CreateProvider() =>
        new(
            typeof(LocalizationResourcesAnchor).Assembly,
            LocalizationResourcesAnchor.ResourceBaseName);
}
