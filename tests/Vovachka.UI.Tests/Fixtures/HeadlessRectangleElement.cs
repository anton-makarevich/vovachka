using Gum.Wireframe;
using RenderingLibrary.Graphics;

namespace Sanet.Vovachka.UI.Tests.Fixtures;

/// <summary>Headless Gum rectangle element exposing the variables used by overlay panel backgrounds.</summary>
internal class HeadlessRectangleElement : GraphicalUiElement
{
    public HeadlessRectangleElement()
        : base(new InvisibleRenderable(), null)
    {
    }

    public bool IsFilled { get; set; }

    public int FillRed { get; set; }

    public int FillGreen { get; set; }

    public int FillBlue { get; set; }

    public int FillAlpha { get; set; }

    public int StrokeRed { get; set; }

    public int StrokeGreen { get; set; }

    public int StrokeBlue { get; set; }

    public int StrokeAlpha { get; set; }

    public virtual float StrokeWidth { get; set; }
}
