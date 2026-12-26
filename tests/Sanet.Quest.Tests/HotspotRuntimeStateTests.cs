using Sanet.Quest.State;

namespace Sanet.Quest.Tests;

public class HotspotRuntimeStateTests
{
    [Fact]
    public void Clone_WithOverrides_CreatesIndependentCopy()
    {
        var original = new HotspotRuntimeState
        {
            VisibleOverride = false,
            EnabledOverride = true
        };

        var clone = original.Clone();

        clone.ShouldNotBeSameAs(original);
        clone.VisibleOverride.ShouldBe(false);
        clone.EnabledOverride.ShouldBe(true);

        clone.VisibleOverride = true;
        clone.EnabledOverride = false;

        original.VisibleOverride.ShouldBe(false);
        original.EnabledOverride.ShouldBe(true);
    }

    [Fact]
    public void Clone_WithoutOverrides_PreservesNullOverrides()
    {
        var original = new HotspotRuntimeState();

        var clone = original.Clone();

        clone.VisibleOverride.ShouldBeNull();
        clone.EnabledOverride.ShouldBeNull();
    }
}
