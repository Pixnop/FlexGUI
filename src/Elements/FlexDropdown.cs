using System;
using System.Collections.Generic;
using System.Linq;
using FlexGUI.Core;
using Vintagestory.API.Client;

namespace FlexGUI.Elements
{
    /// <summary>
    /// A dropdown/select element with responsive sizing.
    /// </summary>
    public class FlexDropdown : FlexElement
    {
        private int _selectedIndex = -1;
        private List<DropdownOption> _options = new();

        /// <summary>
        /// The list of available options.
        /// </summary>
        public IReadOnlyList<DropdownOption> Options => _options;

        /// <summary>
        /// Currently selected index (-1 if none).
        /// </summary>
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (value >= -1 && value < _options.Count && value != _selectedIndex)
                {
                    _selectedIndex = value;
                    OnSelectionChanged?.Invoke(_selectedIndex, SelectedValue);
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Currently selected value (null if none).
        /// </summary>
        public string? SelectedValue => _selectedIndex >= 0 && _selectedIndex < _options.Count
            ? _options[_selectedIndex].Value
            : null;

        /// <summary>
        /// Currently selected label (null if none).
        /// </summary>
        public string? SelectedLabel => _selectedIndex >= 0 && _selectedIndex < _options.Count
            ? _options[_selectedIndex].Label
            : null;

        /// <summary>
        /// Fired when selection changes.
        /// </summary>
        public Action<int, string?>? OnSelectionChanged { get; set; }

        /// <summary>
        /// Placeholder text when nothing is selected.
        /// </summary>
        public string Placeholder { get; set; } = "Select...";

        /// <summary>
        /// Default height for the dropdown.
        /// </summary>
        public double DefaultHeight { get; set; } = 30;

        /// <summary>
        /// Whether the dropdown is enabled.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Element key for GuiComposer.
        /// </summary>
        public string ElementKey => $"dropdown-{Id}";

        public FlexDropdown(string id) : base(id) { }

        public FlexDropdown(string id, IEnumerable<DropdownOption> options, Action<int, string?>? onChange = null)
            : base(id)
        {
            _options = options.ToList();
            OnSelectionChanged = onChange;
        }

        /// <summary>
        /// Adds an option to the dropdown.
        /// </summary>
        public void AddOption(string value, string label)
        {
            _options.Add(new DropdownOption(value, label));
            MarkDirty();
        }

        /// <summary>
        /// Adds multiple options.
        /// </summary>
        public void AddOptions(IEnumerable<DropdownOption> options)
        {
            _options.AddRange(options);
            MarkDirty();
        }

        /// <summary>
        /// Clears all options.
        /// </summary>
        public void ClearOptions()
        {
            _options.Clear();
            _selectedIndex = -1;
            MarkDirty();
        }

        /// <summary>
        /// Selects an option by value.
        /// </summary>
        public void SelectByValue(string value)
        {
            var index = _options.FindIndex(o => o.Value == value);
            if (index >= 0)
            {
                SelectedIndex = index;
            }
        }

        /// <summary>
        /// Selects an option by label.
        /// </summary>
        public void SelectByLabel(string label)
        {
            var index = _options.FindIndex(o => o.Label == label);
            if (index >= 0)
            {
                SelectedIndex = index;
            }
        }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = new FlexBounds
            {
                X = availableBounds.X,
                Y = availableBounds.Y
            };

            bounds.Width = Layout.Width.IsAuto
                ? availableBounds.Width
                : Layout.Width.Resolve(availableBounds.Width);

            bounds.Height = Layout.Height.IsAuto
                ? DefaultHeight * Style.Scale
                : Layout.Height.Resolve(availableBounds.Height);

            return bounds;
        }

        public override void Render(GuiComposer composer)
        {
            var elementBounds = ToElementBounds();

            // Prepare values and names arrays for VS dropdown
            var values = _options.Select(o => o.Value).ToArray();
            var names = _options.Select(o => o.Label).ToArray();

            if (values.Length == 0)
            {
                values = new[] { "" };
                names = new[] { Placeholder };
            }

            composer.AddDropDown(
                values,
                names,
                Math.Max(0, _selectedIndex),
                OnDropdownChanged,
                elementBounds,
                ElementKey
            );
        }

        private void OnDropdownChanged(string value, bool selected)
        {
            if (selected && Enabled)
            {
                var index = _options.FindIndex(o => o.Value == value);
                SelectedIndex = index;
            }
        }
    }

    /// <summary>
    /// Represents an option in a dropdown.
    /// </summary>
    public class DropdownOption
    {
        /// <summary>
        /// The internal value.
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// The display label.
        /// </summary>
        public string Label { get; }

        public DropdownOption(string value, string label)
        {
            Value = value;
            Label = label;
        }

        public DropdownOption(string valueAndLabel)
        {
            Value = valueAndLabel;
            Label = valueAndLabel;
        }
    }
}
