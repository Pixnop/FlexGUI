using System;
using FlexGUI.Core;
using Vintagestory.API.Client;

namespace FlexGUI.Elements
{
    /// <summary>
    /// A checkbox/toggle element with responsive sizing.
    /// </summary>
    public class FlexCheckbox : FlexElement
    {
        private bool _isChecked;

        /// <summary>
        /// Whether the checkbox is checked.
        /// </summary>
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    OnCheckedChanged?.Invoke(_isChecked);
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Label text displayed next to the checkbox.
        /// </summary>
        public string Label { get; set; } = "";

        /// <summary>
        /// Whether the checkbox is enabled.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Fired when the checked state changes.
        /// </summary>
        public Action<bool>? OnCheckedChanged { get; set; }

        /// <summary>
        /// Size of the checkbox.
        /// </summary>
        public double CheckboxSize { get; set; } = 20;

        /// <summary>
        /// Gap between checkbox and label.
        /// </summary>
        public double LabelGap { get; set; } = 8;

        /// <summary>
        /// Element key for GuiComposer.
        /// </summary>
        public string ElementKey => $"checkbox-{Id}";

        public FlexCheckbox(string id) : base(id) { }

        public FlexCheckbox(string id, string label, bool initialValue = false, Action<bool>? onChange = null)
            : base(id)
        {
            Label = label;
            _isChecked = initialValue;
            OnCheckedChanged = onChange;
        }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = new FlexBounds
            {
                X = availableBounds.X,
                Y = availableBounds.Y
            };

            double scaledCheckboxSize = CheckboxSize * Style.Scale;

            // Width: checkbox + gap + label
            if (Layout.Width.IsAuto)
            {
                double labelWidth = string.IsNullOrEmpty(Label)
                    ? 0
                    : Label.Length * Style.FontSize * 0.5;
                bounds.Width = scaledCheckboxSize + LabelGap + labelWidth;
            }
            else
            {
                bounds.Width = Layout.Width.Resolve(availableBounds.Width);
            }

            // Height: checkbox or font height, whichever is larger
            bounds.Height = Layout.Height.IsAuto
                ? Math.Max(scaledCheckboxSize, Style.FontSize * 1.2)
                : Layout.Height.Resolve(availableBounds.Height);

            return bounds;
        }

        public override void Render(GuiComposer composer)
        {
            var bounds = ComputedBounds;
            double scaledSize = CheckboxSize * Style.Scale;

            // Checkbox bounds
            var checkboxBounds = ElementBounds.Fixed(
                bounds.X,
                bounds.Y + (bounds.Height - scaledSize) / 2,
                scaledSize,
                scaledSize
            );

            // Add switch/toggle element
            composer.AddSwitch(
                OnSwitchToggle,
                checkboxBounds,
                ElementKey
            );

            // Add label if present
            if (!string.IsNullOrEmpty(Label))
            {
                var labelBounds = ElementBounds.Fixed(
                    bounds.X + scaledSize + LabelGap,
                    bounds.Y,
                    bounds.Width - scaledSize - LabelGap,
                    bounds.Height
                );

                composer.AddStaticText(
                    Label,
                    CairoFont.WhiteDetailText().WithFontSize((float)Style.FontSize),
                    labelBounds
                );
            }
        }

        private void OnSwitchToggle(bool newValue)
        {
            if (Enabled)
            {
                IsChecked = newValue;
            }
        }

        /// <summary>
        /// Toggles the checked state.
        /// </summary>
        public void Toggle()
        {
            if (Enabled)
            {
                IsChecked = !IsChecked;
            }
        }

        /// <summary>
        /// Sets the checked state programmatically.
        /// </summary>
        public void SetChecked(bool value)
        {
            IsChecked = value;
        }
    }
}
