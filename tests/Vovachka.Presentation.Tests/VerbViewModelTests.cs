using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Vovachka.Presentation.Tests.Fixtures;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation.Tests;

public class VerbViewModelTests
{
    [Fact]
    public void Constructor_ProjectsDefinitionPropertiesAndLocalizedText()
    {
        var definition = new VerbDefinition(
            new VerbId("verb.test"),
            new TextKey("text.test.verb"),
            "cursor.test",
            AcceptsScenePosition: true,
            AcceptsTarget: false,
            DefaultApproach: InteractionApproach.WalkOnly);

        var sut = new VerbViewModel(definition, TestGameFactory.CreateLocalization());

        sut.Id.ShouldBe(new VerbId("verb.test"));
        sut.IdValue.ShouldBe("verb.test");
        sut.NameKey.ShouldBe(new TextKey("text.test.verb"));
        sut.Name.ShouldBe("loc:text.test.verb");
        sut.CursorKey.ShouldBe("cursor.test");
        sut.AcceptsScenePosition.ShouldBeTrue();
        sut.AcceptsTarget.ShouldBeFalse();
        sut.DefaultApproach.ShouldBe(InteractionApproach.WalkOnly);
    }
}
