using System;
using FlexGUI.Core;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace FlexGUI.Elements
{
    /// <summary>
    /// A button element with responsive sizing.
    /// </summary>
    public class FlexButton : FlexElement
    {
        /// <summary>
        /// Button label text.
        /// </summary>
        public string Label { get; set; } = "";

        /// <summary>
        /// Whether the button is currently enabled.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Click handler.
        /// </summary>
        public Action? OnClick { get; set; }

        /// <summary>
        /// Internal key for GuiComposer element retrieval.
        /// </summary>
        public string ElementKey => $"btn-{Id}";

        /// <summary>
        /// Button style variant.
        /// </summary>
        public ButtonStyle ButtonStyle { get; set; } = ButtonStyle.Normal;

        /// <summary>
        /// Minimum width for the button.
        /// </summary>
        public double MinButtonWidth { get; set; } = 80;

        /// <summary>
        /// Minimum height for the button.
        /// </summary>
        public double MinButtonHeight { get; set; } = 25;

        public FlexButton(string id) : base(id) { }

        public FlexButton(string id, string label, Action? onClick = null) : base(id)
        {
            Label = label;
            OnClick = onClick;
        }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = new FlexBounds
            {
                X = availableBounds.X,
                Y = availableBounds.Y
            };

            double scale = Style.Scale;

            // Calculate width
            if (Layout.Width.IsAuto)
            {
                // Auto-size based on label
                double estimatedWidth = Label.Length * Style.FontSize * 0.6 + 20; // padding
                bounds.Width = Math.Max(MinButtonWidth * scale, estimatedWidth);
            }
            else
            {
                bounds.Width = Layout.Width.Resolve(availableBounds.Width);
            }

            // Calculate height
            if (Layout.Height.IsAuto)
            {
                bounds.Height = Math.Max(MinButtonHeight * scale, Style.FontSize * 2);
            }
            else
            {
                bounds.Height = Layout.Height.Resolve(availableBounds.Height);
            }

            // Apply min constraints
            bounds.Width = Math.Max(bounds.Width, MinButtonWidth * scale);
            bounds.Height = Math.Max(bounds.Height, MinButtonHeight * scale);

            return bounds;
        }

        public override void Render(GuiComposer composer)
        {
            var bounds = ToElementBounds();

            switch (ButtonStyle)
            {
                case ButtonStyle.Small:
                    composer.AddSmallButton(Label, HandleClick, bounds, EnumButtonStyle.Small, ElementKey);
                    break;

                case ButtonStyle.Large:
                    composer.AddButton(Label, HandleClick, bounds, EnumButtonStyle.Normal, ElementKey);
                    break;

                case ButtonStyle.Normal:
                default:
                    composer.AddButton(Label, HandleClick, bounds, EnumButtonStyle.Normal, ElementKey);
                    break;
            }
        }

        private bool HandleClick()
        {
            if (Enabled)
            {
                OnClick?.Invoke();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Updates the button label.
        /// </summary>
        public void SetLabel(string newLabel)
        {
            if (Label != newLabel)
            {
                Label = newLabel;
                MarkDirty();
                Invalidate();
            }
        }

        /// <summary>
        /// Sets the enabled state of the button.
        /// </summary>
        public void SetEnabled(bool enabled)
        {
            Enabled = enabled;
        }
    }

    public enum ButtonStyle
    {
        Normal,
        Small,
        Large
    }
}
