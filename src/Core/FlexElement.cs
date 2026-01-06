using System;
using System.Collections.Generic;
using Vintagestory.API.Client;

namespace FlexGUI.Core
{
    /// <summary>
    /// Base class for all FlexGUI reactive elements.
    /// Provides automatic layout computation and responsive sizing.
    /// </summary>
    public abstract class FlexElement
    {
        #region Properties

        /// <summary>
        /// Unique identifier for this element.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Parent element in the layout hierarchy.
        /// </summary>
        public FlexElement? Parent { get; internal set; }

        /// <summary>
        /// Child elements within this container.
        /// </summary>
        public List<FlexElement> Children { get; } = new();

        /// <summary>
        /// Layout configuration for this element.
        /// </summary>
        public FlexLayout Layout { get; set; } = new();

        /// <summary>
        /// Style configuration for this element.
        /// </summary>
        public FlexStyle Style { get; set; } = new();

        /// <summary>
        /// Computed bounds after layout calculation.
        /// </summary>
        public FlexBounds ComputedBounds { get; protected set; } = new();

        /// <summary>
        /// Whether this element is currently visible.
        /// </summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>
        /// Whether the element needs layout recalculation.
        /// </summary>
        public bool IsDirty { get; protected set; } = true;

        #endregion

        #region Events

        /// <summary>
        /// Fired when the element's bounds change.
        /// </summary>
        public event Action<FlexBounds>? OnBoundsChanged;

        /// <summary>
        /// Fired when the element needs to be redrawn.
        /// </summary>
        public event Action? OnInvalidated;

        #endregion

        #region Constructor

        protected FlexElement(string id)
        {
            Id = id;
        }

        #endregion

        #region Layout Methods

        /// <summary>
        /// Adds a child element to this container.
        /// </summary>
        public void AddChild(FlexElement child)
        {
            child.Parent = this;
            Children.Add(child);
            MarkDirty();
        }

        /// <summary>
        /// Removes a child element from this container.
        /// </summary>
        public void RemoveChild(FlexElement child)
        {
            if (Children.Remove(child))
            {
                child.Parent = null;
                MarkDirty();
            }
        }

        /// <summary>
        /// Marks this element and its ancestors as needing layout recalculation.
        /// </summary>
        public void MarkDirty()
        {
            IsDirty = true;
            Parent?.MarkDirty();
        }

        /// <summary>
        /// Invalidates the visual representation of this element.
        /// </summary>
        public void Invalidate()
        {
            OnInvalidated?.Invoke();
        }

        /// <summary>
        /// Computes the layout for this element and its children.
        /// </summary>
        public virtual void ComputeLayout(FlexBounds availableBounds)
        {
            if (!IsDirty) return;

            // Calculate own bounds based on layout rules
            ComputedBounds = CalculateBounds(availableBounds);

            // Layout children
            LayoutChildren();

            IsDirty = false;
            OnBoundsChanged?.Invoke(ComputedBounds);
        }

        /// <summary>
        /// Calculates the bounds for this element within available space.
        /// </summary>
        protected abstract FlexBounds CalculateBounds(FlexBounds availableBounds);

        /// <summary>
        /// Layouts child elements within this container.
        /// </summary>
        protected virtual void LayoutChildren()
        {
            // Default: no special child layout
            foreach (var child in Children)
            {
                child.ComputeLayout(ComputedBounds);
            }
        }

        #endregion

        #region Rendering

        /// <summary>
        /// Converts this FlexElement to Vintage Story ElementBounds.
        /// </summary>
        public virtual ElementBounds ToElementBounds()
        {
            return ElementBounds.Fixed(
                ComputedBounds.X,
                ComputedBounds.Y,
                ComputedBounds.Width,
                ComputedBounds.Height
            );
        }

        /// <summary>
        /// Renders this element using the GuiComposer.
        /// </summary>
        public abstract void Render(GuiComposer composer);

        #endregion
    }
}
