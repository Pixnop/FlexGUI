using System;
using FlexGUI.Core;
using Vintagestory.API.Client;

namespace FlexGUI.Elements
{
    /// <summary>
    /// A container with scrollable content.
    /// </summary>
    public class FlexScrollContainer : FlexContainer
    {
        private double _scrollPosition = 0;
        private double _contentHeight = 0;
        private double _viewportHeight = 0;

        /// <summary>
        /// Whether horizontal scrolling is enabled.
        /// </summary>
        public bool HorizontalScroll { get; set; } = false;

        /// <summary>
        /// Whether vertical scrolling is enabled.
        /// </summary>
        public bool VerticalScroll { get; set; } = true;

        /// <summary>
        /// Width of the scrollbar.
        /// </summary>
        public double ScrollbarWidth { get; set; } = 10;

        /// <summary>
        /// Current scroll position (0.0 to 1.0).
        /// </summary>
        public double ScrollPosition
        {
            get => _scrollPosition;
            set
            {
                _scrollPosition = Math.Clamp(value, 0, 1);
                Invalidate();
            }
        }

        /// <summary>
        /// Key for the scrollbar element in GuiComposer.
        /// </summary>
        public string ScrollbarKey => $"scrollbar-{Id}";

        /// <summary>
        /// Key for the clip area element.
        /// </summary>
        public string ClipKey => $"clip-{Id}";

        public FlexScrollContainer(string id) : base(id)
        {
            Layout.Direction = FlexDirection.Column;
        }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = base.CalculateBounds(availableBounds);

            // Reserve space for scrollbar if vertical scroll is enabled
            if (VerticalScroll)
            {
                bounds.Width -= ScrollbarWidth + 5;
            }

            _viewportHeight = bounds.Height;

            return bounds;
        }

        protected override void LayoutChildren()
        {
            // Calculate total content height
            _contentHeight = 0;
            foreach (var child in Children)
            {
                // Give each child the full width but auto height
                var childBounds = new FlexBounds(
                    ComputedBounds.X + ComputedBounds.PaddingLeft,
                    ComputedBounds.Y + ComputedBounds.PaddingTop + _contentHeight,
                    ComputedBounds.ContentWidth,
                    ComputedBounds.ContentHeight
                );

                child.ComputeLayout(childBounds);
                _contentHeight += child.ComputedBounds.Height + Layout.Gap;
            }

            // Remove last gap
            if (Children.Count > 0)
            {
                _contentHeight -= Layout.Gap;
            }
        }

        /// <summary>
        /// Gets the maximum scroll offset.
        /// </summary>
        public double MaxScrollOffset => Math.Max(0, _contentHeight - _viewportHeight);

        /// <summary>
        /// Gets the current scroll offset in pixels.
        /// </summary>
        public double CurrentScrollOffset => _scrollPosition * MaxScrollOffset;

        /// <summary>
        /// Scrolls by a delta amount.
        /// </summary>
        public void ScrollBy(double delta)
        {
            if (MaxScrollOffset <= 0) return;

            double newOffset = CurrentScrollOffset + delta;
            ScrollPosition = newOffset / MaxScrollOffset;
        }

        /// <summary>
        /// Scrolls to show a specific child element.
        /// </summary>
        public void ScrollToChild(FlexElement child)
        {
            if (!Children.Contains(child)) return;

            double childTop = child.ComputedBounds.Y - ComputedBounds.Y;
            double childBottom = childTop + child.ComputedBounds.Height;

            double viewTop = CurrentScrollOffset;
            double viewBottom = viewTop + _viewportHeight;

            if (childTop < viewTop)
            {
                // Scroll up to show child
                ScrollPosition = childTop / MaxScrollOffset;
            }
            else if (childBottom > viewBottom)
            {
                // Scroll down to show child
                ScrollPosition = (childBottom - _viewportHeight) / MaxScrollOffset;
            }
        }

        public override void Render(GuiComposer composer)
        {
            var bounds = ToElementBounds();
            var clipBounds = bounds.FlatCopy();

            // Create scrollbar bounds
            var scrollbarBounds = ElementBounds.Fixed(
                ComputedBounds.Right - ScrollbarWidth,
                ComputedBounds.Y,
                ScrollbarWidth,
                ComputedBounds.Height
            );

            // Begin clip area
            composer.BeginClip(clipBounds);

            // Render children with scroll offset applied
            foreach (var child in Children)
            {
                if (!child.IsVisible) continue;

                // Offset child position by scroll
                var childBounds = child.ComputedBounds.Clone();
                childBounds.Y -= CurrentScrollOffset;

                // Only render if visible in viewport
                if (childBounds.Bottom >= ComputedBounds.Y &&
                    childBounds.Y <= ComputedBounds.Bottom)
                {
                    child.Render(composer);
                }
            }

            composer.EndClip();

            // Add scrollbar if needed
            if (VerticalScroll && MaxScrollOffset > 0)
            {
                composer.AddVerticalScrollbar(
                    OnScrollbarChanged,
                    scrollbarBounds,
                    ScrollbarKey
                );

                // Set scrollbar heights after composition
                var scrollbar = composer.GetScrollbar(ScrollbarKey);
                scrollbar?.SetHeights((float)_viewportHeight, (float)_contentHeight);
            }
        }

        private void OnScrollbarChanged(float value)
        {
            _scrollPosition = value;
            Invalidate();
        }
    }
}
