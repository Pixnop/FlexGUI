using System;
using FlexGUI.Core;
using Vintagestory.API.Client;

namespace FlexGUI.Elements
{
    /// <summary>
    /// A slider/range input element with responsive sizing.
    /// </summary>
    public class FlexSlider : FlexElement
    {
        private double _value;

        /// <summary>
        /// Current value of the slider.
        /// </summary>
        public double Value
        {
            get => _value;
            set
            {
                _value = Math.Clamp(value, MinValue, MaxValue);
                OnValueChanged?.Invoke(_value);
                Invalidate();
            }
        }

        /// <summary>
        /// Minimum value.
        /// </summary>
        public double MinValue { get; set; } = 0;

        /// <summary>
        /// Maximum value.
        /// </summary>
        public double MaxValue { get; set; } = 100;

        /// <summary>
        /// Step increment for value changes.
        /// </summary>
        public double Step { get; set; } = 1;

        /// <summary>
        /// Whether to show the current value label.
        /// </summary>
        public bool ShowValue { get; set; } = true;

        /// <summary>
        /// Format string for the value label.
        /// </summary>
        public string ValueFormat { get; set; } = "{0:F1}";

        /// <summary>
        /// Orientation of the slider.
        /// </summary>
        public SliderOrientation Orientation { get; set; } = SliderOrientation.Horizontal;

        /// <summary>
        /// Height of the slider track.
        /// </summary>
        public double TrackHeight { get; set; } = 20;

        /// <summary>
        /// Fired when the value changes.
        /// </summary>
        public Action<double>? OnValueChanged { get; set; }

        /// <summary>
        /// Element key for GuiComposer.
        /// </summary>
        public string ElementKey => $"slider-{Id}";

        public FlexSlider(string id) : base(id)
        {
            _value = MinValue;
        }

        public FlexSlider(string id, double min, double max, double initial, Action<double>? onChange = null) : base(id)
        {
            MinValue = min;
            MaxValue = max;
            _value = Math.Clamp(initial, min, max);
            OnValueChanged = onChange;
        }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = new FlexBounds
            {
                X = availableBounds.X,
                Y = availableBounds.Y
            };

            if (Orientation == SliderOrientation.Horizontal)
            {
                bounds.Width = Layout.Width.IsAuto
                    ? availableBounds.Width
                    : Layout.Width.Resolve(availableBounds.Width);
                bounds.Height = Layout.Height.IsAuto
                    ? TrackHeight * Style.Scale
                    : Layout.Height.Resolve(availableBounds.Height);
            }
            else
            {
                bounds.Width = Layout.Width.IsAuto
                    ? TrackHeight * Style.Scale
                    : Layout.Width.Resolve(availableBounds.Width);
                bounds.Height = Layout.Height.IsAuto
                    ? availableBounds.Height
                    : Layout.Height.Resolve(availableBounds.Height);
            }

            return bounds;
        }

        public override void Render(GuiComposer composer)
        {
            var elementBounds = ToElementBounds();

            // Calculate normalized value (0-1)
            double normalizedValue = (MaxValue > MinValue)
                ? (_value - MinValue) / (MaxValue - MinValue)
                : 0;

            // Use Vintage Story's slider
            composer.AddSlider(
                OnSliderChanged,
                elementBounds,
                ElementKey
            );

            // Set slider value after adding
            // Note: This needs to be done after Compose() is called
        }

        private bool OnSliderChanged(int newValue)
        {
            // Vintage Story sliders use int values 0-100 by default
            double normalizedValue = newValue / 100.0;
            double actualValue = MinValue + normalizedValue * (MaxValue - MinValue);

            // Apply stepping
            if (Step > 0)
            {
                actualValue = Math.Round(actualValue / Step) * Step;
            }

            Value = actualValue;
            return true;
        }

        /// <summary>
        /// Sets the slider value programmatically.
        /// </summary>
        public void SetValue(double newValue)
        {
            Value = Math.Clamp(newValue, MinValue, MaxValue);
        }

        /// <summary>
        /// Gets the normalized value (0-1).
        /// </summary>
        public double NormalizedValue => (MaxValue > MinValue)
            ? (_value - MinValue) / (MaxValue - MinValue)
            : 0;
    }

    public enum SliderOrientation
    {
        Horizontal,
        Vertical
    }
}
