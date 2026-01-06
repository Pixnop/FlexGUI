namespace FlexGUI.Core
{
    /// <summary>
    /// Visual styling for a FlexElement.
    /// Designed to match Vintage Story's vanilla aesthetic.
    /// </summary>
    public class FlexStyle
    {
        #region Colors

        /// <summary>
        /// Background color (RGBA).
        /// </summary>
        public FlexColor? BackgroundColor { get; set; }

        /// <summary>
        /// Border color.
        /// </summary>
        public FlexColor? BorderColor { get; set; }

        /// <summary>
        /// Text/foreground color.
        /// </summary>
        public FlexColor TextColor { get; set; } = FlexColor.White;

        #endregion

        #region Border

        /// <summary>
        /// Border width on each side.
        /// </summary>
        public FlexEdges BorderWidth { get; set; } = new();

        /// <summary>
        /// Corner radius for rounded borders.
        /// </summary>
        public double BorderRadius { get; set; } = 0;

        #endregion

        #region Typography

        /// <summary>
        /// Font size in points.
        /// </summary>
        public double FontSize { get; set; } = 14;

        /// <summary>
        /// Font weight.
        /// </summary>
        public FlexFontWeight FontWeight { get; set; } = FlexFontWeight.Normal;

        /// <summary>
        /// Text alignment.
        /// </summary>
        public FlexTextAlign TextAlign { get; set; } = FlexTextAlign.Left;

        /// <summary>
        /// Line height multiplier.
        /// </summary>
        public double LineHeight { get; set; } = 1.2;

        #endregion

        #region Effects

        /// <summary>
        /// Opacity (0.0 to 1.0).
        /// </summary>
        public double Opacity { get; set; } = 1.0;

        /// <summary>
        /// Whether to draw Vintage Story's standard dialog background.
        /// </summary>
        public bool UseVanillaBackground { get; set; } = true;

        /// <summary>
        /// Whether to draw Vintage Story's inset style.
        /// </summary>
        public bool UseVanillaInset { get; set; } = false;

        #endregion

        #region Scaling

        /// <summary>
        /// Scale factor for responsive sizing.
        /// </summary>
        public double Scale { get; set; } = 1.0;

        /// <summary>
        /// Whether to scale with GUI settings.
        /// </summary>
        public bool ScaleWithGui { get; set; } = true;

        #endregion
    }

    /// <summary>
    /// RGBA color representation.
    /// </summary>
    public struct FlexColor
    {
        public byte R { get; }
        public byte G { get; }
        public byte B { get; }
        public byte A { get; }

        public FlexColor(byte r, byte g, byte b, byte a = 255)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public double[] ToDoubleArray() => new[]
        {
            R / 255.0, G / 255.0, B / 255.0, A / 255.0
        };

        #region Predefined Colors (Vintage Story Palette)

        public static FlexColor White => new(255, 255, 255);
        public static FlexColor Black => new(0, 0, 0);
        public static FlexColor Transparent => new(0, 0, 0, 0);

        // Vanilla VS colors
        public static FlexColor VsDialogBg => new(38, 38, 38, 230);
        public static FlexColor VsInset => new(20, 20, 20, 200);
        public static FlexColor VsBorder => new(60, 60, 60);
        public static FlexColor VsHighlight => new(100, 100, 80);
        public static FlexColor VsText => new(220, 220, 200);
        public static FlexColor VsTextDim => new(150, 150, 140);

        #endregion
    }

    public enum FlexFontWeight
    {
        Normal,
        Bold
    }

    public enum FlexTextAlign
    {
        Left,
        Center,
        Right
    }
}
