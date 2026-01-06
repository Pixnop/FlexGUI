using System;
using System.Collections.Generic;
using Vintagestory.API.Client;

namespace FlexGUI.Core
{
    /// <summary>
    /// A container element that implements flexbox-like layout.
    /// </summary>
    public class FlexContainer : FlexElement
    {
        public FlexContainer(string id) : base(id) { }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = new FlexBounds
            {
                X = availableBounds.X + Layout.Margin.Left,
                Y = availableBounds.Y + Layout.Margin.Top,
                PaddingTop = Layout.Padding.Top,
                PaddingRight = Layout.Padding.Right,
                PaddingBottom = Layout.Padding.Bottom,
                PaddingLeft = Layout.Padding.Left
            };

            // Calculate width
            if (!Layout.Width.IsAuto)
            {
                bounds.Width = Layout.Width.Resolve(availableBounds.Width);
            }
            else
            {
                bounds.Width = availableBounds.Width - Layout.Margin.Horizontal;
            }

            // Calculate height
            if (!Layout.Height.IsAuto)
            {
                bounds.Height = Layout.Height.Resolve(availableBounds.Height);
            }
            else
            {
                bounds.Height = availableBounds.Height - Layout.Margin.Vertical;
            }

            // Apply constraints
            if (!Layout.MinWidth.IsAuto)
                bounds.Width = Math.Max(bounds.Width, Layout.MinWidth.Resolve(availableBounds.Width));
            if (!Layout.MaxWidth.IsNone)
                bounds.Width = Math.Min(bounds.Width, Layout.MaxWidth.Resolve(availableBounds.Width));
            if (!Layout.MinHeight.IsAuto)
                bounds.Height = Math.Max(bounds.Height, Layout.MinHeight.Resolve(availableBounds.Height));
            if (!Layout.MaxHeight.IsNone)
                bounds.Height = Math.Min(bounds.Height, Layout.MaxHeight.Resolve(availableBounds.Height));

            return bounds;
        }

        protected override void LayoutChildren()
        {
            if (Children.Count == 0) return;

            bool isRow = Layout.Direction == FlexDirection.Row ||
                         Layout.Direction == FlexDirection.RowReverse;

            double mainAxisSize = isRow ? ComputedBounds.ContentWidth : ComputedBounds.ContentHeight;
            double crossAxisSize = isRow ? ComputedBounds.ContentHeight : ComputedBounds.ContentWidth;

            // Calculate flex items
            var items = new List<FlexItemInfo>();
            double totalBasis = 0;
            double totalGrow = 0;
            double totalShrink = 0;

            foreach (var child in Children)
            {
                var info = new FlexItemInfo
                {
                    Element = child,
                    Grow = child.Layout.Grow,
                    Shrink = child.Layout.Shrink
                };

                // Calculate basis
                if (!child.Layout.Basis.IsAuto)
                {
                    info.Basis = child.Layout.Basis.Resolve(mainAxisSize);
                }
                else if (isRow && !child.Layout.Width.IsAuto)
                {
                    info.Basis = child.Layout.Width.Resolve(mainAxisSize);
                }
                else if (!isRow && !child.Layout.Height.IsAuto)
                {
                    info.Basis = child.Layout.Height.Resolve(mainAxisSize);
                }
                else
                {
                    info.Basis = 0; // Will be calculated from content
                }

                items.Add(info);
                totalBasis += info.Basis;
                totalGrow += info.Grow;
                totalShrink += info.Shrink;
            }

            // Calculate gaps
            double totalGap = Layout.Gap * (Children.Count - 1);
            double freeSpace = mainAxisSize - totalBasis - totalGap;

            // Distribute free space
            foreach (var item in items)
            {
                if (freeSpace > 0 && totalGrow > 0)
                {
                    item.MainSize = item.Basis + (freeSpace * item.Grow / totalGrow);
                }
                else if (freeSpace < 0 && totalShrink > 0)
                {
                    item.MainSize = item.Basis + (freeSpace * item.Shrink / totalShrink);
                }
                else
                {
                    item.MainSize = item.Basis;
                }

                item.MainSize = Math.Max(0, item.MainSize);
            }

            // Position items
            double mainOffset = CalculateJustifyOffset(freeSpace, items.Count);
            double contentX = ComputedBounds.X + ComputedBounds.PaddingLeft;
            double contentY = ComputedBounds.Y + ComputedBounds.PaddingTop;

            foreach (var item in items)
            {
                var childBounds = new FlexBounds();

                if (isRow)
                {
                    childBounds.X = contentX + mainOffset;
                    childBounds.Y = contentY;
                    childBounds.Width = item.MainSize;
                    childBounds.Height = crossAxisSize;
                    mainOffset += item.MainSize + Layout.Gap;
                }
                else
                {
                    childBounds.X = contentX;
                    childBounds.Y = contentY + mainOffset;
                    childBounds.Width = crossAxisSize;
                    childBounds.Height = item.MainSize;
                    mainOffset += item.MainSize + Layout.Gap;
                }

                // Apply cross-axis alignment
                ApplyCrossAlignment(item.Element, ref childBounds, crossAxisSize, isRow);

                item.Element.ComputeLayout(childBounds);
            }
        }

        private double CalculateJustifyOffset(double freeSpace, int itemCount)
        {
            if (freeSpace <= 0) return 0;

            return Layout.JustifyContent switch
            {
                FlexJustify.Start => 0,
                FlexJustify.End => freeSpace,
                FlexJustify.Center => freeSpace / 2,
                _ => 0
            };
        }

        private void ApplyCrossAlignment(FlexElement element, ref FlexBounds bounds, double crossAxisSize, bool isRow)
        {
            var align = element.Layout.AlignSelf != FlexAlign.Auto
                ? element.Layout.AlignSelf
                : Layout.AlignItems;

            // For stretch, use full cross axis size (default)
            if (align == FlexAlign.Stretch) return;

            double elementCrossSize = isRow
                ? element.Layout.Height.Resolve(crossAxisSize)
                : element.Layout.Width.Resolve(crossAxisSize);

            if (elementCrossSize <= 0)
                elementCrossSize = crossAxisSize;

            double offset = align switch
            {
                FlexAlign.Start => 0,
                FlexAlign.End => crossAxisSize - elementCrossSize,
                FlexAlign.Center => (crossAxisSize - elementCrossSize) / 2,
                _ => 0
            };

            if (isRow)
            {
                bounds.Y += offset;
                bounds.Height = elementCrossSize;
            }
            else
            {
                bounds.X += offset;
                bounds.Width = elementCrossSize;
            }
        }

        public override void Render(GuiComposer composer)
        {
            // Render background if configured
            if (Style.UseVanillaBackground)
            {
                composer.AddShadedDialogBG(ToElementBounds(), false);
            }

            // Render children
            foreach (var child in Children)
            {
                if (child.IsVisible)
                {
                    child.Render(composer);
                }
            }
        }

        private class FlexItemInfo
        {
            public FlexElement Element { get; set; } = null!;
            public double Basis { get; set; }
            public double MainSize { get; set; }
            public float Grow { get; set; }
            public float Shrink { get; set; }
        }
    }
}
