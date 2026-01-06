using FlexGUI.Core;
using Vintagestory.API.Client;

namespace FlexGUI.Elements
{
    /// <summary>
    /// A text element that scales with its container.
    /// </summary>
    public class FlexText : FlexElement
    {
        /// <summary>
        /// The text content to display.
        /// </summary>
        public string Text { get; set; } = "";

        /// <summary>
        /// Whether to use rich text formatting (VTML).
        /// </summary>
        public bool UseRichText { get; set; } = false;

        /// <summary>
        /// Font configuration.
        /// </summary>
        public CairoFont? Font { get; private set; }

        /// <summary>
        /// Base font size before scaling.
        /// </summary>
        public double BaseFontSize { get; set; } = 14;

        /// <summary>
        /// Minimum font size when scaling down.
        /// </summary>
        public double MinFontSize { get; set; } = 8;

        /// <summary>
        /// Maximum font size when scaling up.
        /// </summary>
        public double MaxFontSize { get; set; } = 32;

        public FlexText(string id) : base(id) { }

        public FlexText(string id, string text) : base(id)
        {
            Text = text;
        }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = new FlexBounds
            {
                X = availableBounds.X,
                Y = availableBounds.Y
            };

            // Calculate scaled font size
            double scale = Style.Scale;
            double scaledFontSize = BaseFontSize * scale;
            scaledFontSize = System.Math.Clamp(scaledFontSize, MinFontSize, MaxFontSize);

            // Update style
            Style.FontSize = scaledFontSize;

            // For auto sizing, estimate based on text length and font size
            if (Layout.Width.IsAuto)
            {
                // Rough estimate: average character width is about 0.5 * font size
                bounds.Width = Text.Length * scaledFontSize * 0.5;
            }
            else
            {
                bounds.Width = Layout.Width.Resolve(availableBounds.Width);
            }

            if (Layout.Height.IsAuto)
            {
                // Single line height estimate
                double lineHeight = scaledFontSize * Style.LineHeight;
                int estimatedLines = EstimateLineCount(bounds.Width, scaledFontSize);
                bounds.Height = lineHeight * estimatedLines;
            }
            else
            {
                bounds.Height = Layout.Height.Resolve(availableBounds.Height);
            }

            return bounds;
        }

        private int EstimateLineCount(double width, double fontSize)
        {
            if (string.IsNullOrEmpty(Text)) return 1;

            double charWidth = fontSize * 0.5;
            double charsPerLine = width / charWidth;
            if (charsPerLine <= 0) return 1;

            return (int)System.Math.Ceiling(Text.Length / charsPerLine);
        }

        public override void Render(GuiComposer composer)
        {
            var bounds = ToElementBounds();
            var color = Style.TextColor.ToDoubleArray();

            if (UseRichText)
            {
                composer.AddRichtext(Text, CairoFont.WhiteDetailText().WithFontSize((float)Style.FontSize), bounds);
            }
            else
            {
                var font = CairoFont.WhiteDetailText()
                    .WithFontSize((float)Style.FontSize)
                    .WithColor(color);

                composer.AddStaticText(Text, font, bounds);
            }
        }

        /// <summary>
        /// Updates the text content and marks the element for relayout.
        /// </summary>
        public void SetText(string newText)
        {
            if (Text != newText)
            {
                Text = newText;
                MarkDirty();
                Invalidate();
            }
        }
    }
}
