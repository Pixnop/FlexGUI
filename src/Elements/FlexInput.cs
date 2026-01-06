using System;
using FlexGUI.Core;
using Vintagestory.API.Client;

namespace FlexGUI.Elements
{
    /// <summary>
    /// A text input field with responsive sizing.
    /// </summary>
    public class FlexInput : FlexElement
    {
        private string _text = "";

        /// <summary>
        /// Current text value.
        /// </summary>
        public string Text
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    _text = value ?? "";
                    OnTextChanged?.Invoke(_text);
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Placeholder text when empty.
        /// </summary>
        public string Placeholder { get; set; } = "";

        /// <summary>
        /// Maximum number of characters allowed.
        /// </summary>
        public int MaxLength { get; set; } = int.MaxValue;

        /// <summary>
        /// Whether this is a password field.
        /// </summary>
        public bool IsPassword { get; set; } = false;

        /// <summary>
        /// Whether the input is read-only.
        /// </summary>
        public bool IsReadOnly { get; set; } = false;

        /// <summary>
        /// Whether to allow multi-line input.
        /// </summary>
        public bool MultiLine { get; set; } = false;

        /// <summary>
        /// Fired when text changes.
        /// </summary>
        public Action<string>? OnTextChanged { get; set; }

        /// <summary>
        /// Fired when Enter is pressed.
        /// </summary>
        public Action<string>? OnSubmit { get; set; }

        /// <summary>
        /// Element key for GuiComposer.
        /// </summary>
        public string ElementKey => $"input-{Id}";

        /// <summary>
        /// Default height for single-line input.
        /// </summary>
        public double DefaultHeight { get; set; } = 30;

        /// <summary>
        /// Default height for multi-line input.
        /// </summary>
        public double MultiLineHeight { get; set; } = 100;

        public FlexInput(string id) : base(id) { }

        public FlexInput(string id, string initialText, Action<string>? onChange = null) : base(id)
        {
            _text = initialText ?? "";
            OnTextChanged = onChange;
        }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = new FlexBounds
            {
                X = availableBounds.X,
                Y = availableBounds.Y
            };

            // Width
            bounds.Width = Layout.Width.IsAuto
                ? availableBounds.Width
                : Layout.Width.Resolve(availableBounds.Width);

            // Height
            if (Layout.Height.IsAuto)
            {
                bounds.Height = MultiLine
                    ? MultiLineHeight * Style.Scale
                    : DefaultHeight * Style.Scale;
            }
            else
            {
                bounds.Height = Layout.Height.Resolve(availableBounds.Height);
            }

            return bounds;
        }

        public override void Render(GuiComposer composer)
        {
            var elementBounds = ToElementBounds();

            if (MultiLine)
            {
                composer.AddTextArea(
                    elementBounds,
                    OnTextAreaChanged,
                    CairoFont.WhiteDetailText().WithFontSize((float)Style.FontSize),
                    ElementKey
                );
            }
            else
            {
                composer.AddTextInput(
                    elementBounds,
                    OnTextInputChanged,
                    CairoFont.WhiteDetailText().WithFontSize((float)Style.FontSize),
                    ElementKey
                );
            }
        }

        private void OnTextInputChanged(string newText)
        {
            // Apply max length
            if (newText.Length > MaxLength)
            {
                newText = newText.Substring(0, MaxLength);
            }

            Text = newText;
        }

        private void OnTextAreaChanged(string newText)
        {
            OnTextInputChanged(newText);
        }

        /// <summary>
        /// Sets the text value programmatically.
        /// </summary>
        public void SetText(string newText)
        {
            Text = newText;
        }

        /// <summary>
        /// Clears the input field.
        /// </summary>
        public void Clear()
        {
            Text = "";
        }

        /// <summary>
        /// Focuses the input field.
        /// </summary>
        public void Focus(GuiComposer composer)
        {
            var element = composer.GetTextInput(ElementKey);
            // element?.Focus(); // If supported
        }
    }
}
