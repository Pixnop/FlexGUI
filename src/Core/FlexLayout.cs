namespace FlexGUI.Core
{
    /// <summary>
    /// Layout configuration for a FlexElement.
    /// Inspired by CSS Flexbox model.
    /// </summary>
    public class FlexLayout
    {
        #region Size Properties

        /// <summary>
        /// Minimum width constraint.
        /// </summary>
        public FlexValue MinWidth { get; set; } = FlexValue.Auto;

        /// <summary>
        /// Maximum width constraint.
        /// </summary>
        public FlexValue MaxWidth { get; set; } = FlexValue.None;

        /// <summary>
        /// Preferred width.
        /// </summary>
        public FlexValue Width { get; set; } = FlexValue.Auto;

        /// <summary>
        /// Minimum height constraint.
        /// </summary>
        public FlexValue MinHeight { get; set; } = FlexValue.Auto;

        /// <summary>
        /// Maximum height constraint.
        /// </summary>
        public FlexValue MaxHeight { get; set; } = FlexValue.None;

        /// <summary>
        /// Preferred height.
        /// </summary>
        public FlexValue Height { get; set; } = FlexValue.Auto;

        #endregion

        #region Flexbox Properties

        /// <summary>
        /// Direction of the main axis (row or column).
        /// </summary>
        public FlexDirection Direction { get; set; } = FlexDirection.Row;

        /// <summary>
        /// Whether items should wrap to new lines.
        /// </summary>
        public FlexWrap Wrap { get; set; } = FlexWrap.NoWrap;

        /// <summary>
        /// Alignment along the main axis.
        /// </summary>
        public FlexJustify JustifyContent { get; set; } = FlexJustify.Start;

        /// <summary>
        /// Alignment along the cross axis.
        /// </summary>
        public FlexAlign AlignItems { get; set; } = FlexAlign.Stretch;

        /// <summary>
        /// Alignment of this element within its parent.
        /// </summary>
        public FlexAlign AlignSelf { get; set; } = FlexAlign.Auto;

        /// <summary>
        /// Flex grow factor.
        /// </summary>
        public float Grow { get; set; } = 0;

        /// <summary>
        /// Flex shrink factor.
        /// </summary>
        public float Shrink { get; set; } = 1;

        /// <summary>
        /// Base size before growing/shrinking.
        /// </summary>
        public FlexValue Basis { get; set; } = FlexValue.Auto;

        #endregion

        #region Spacing

        /// <summary>
        /// Gap between flex items.
        /// </summary>
        public double Gap { get; set; } = 0;

        /// <summary>
        /// Margin around the element.
        /// </summary>
        public FlexEdges Margin { get; set; } = new();

        /// <summary>
        /// Padding inside the element.
        /// </summary>
        public FlexEdges Padding { get; set; } = new();

        #endregion

        #region Position

        /// <summary>
        /// Position mode.
        /// </summary>
        public FlexPosition Position { get; set; } = FlexPosition.Relative;

        /// <summary>
        /// Offset from positioned edges.
        /// </summary>
        public FlexEdges Inset { get; set; } = new();

        #endregion
    }

    /// <summary>
    /// Represents a flexible value (pixels, percentage, or auto).
    /// </summary>
    public struct FlexValue
    {
        public FlexUnit Unit { get; }
        public double Value { get; }

        private FlexValue(FlexUnit unit, double value = 0)
        {
            Unit = unit;
            Value = value;
        }

        public static FlexValue Auto => new(FlexUnit.Auto);
        public static FlexValue None => new(FlexUnit.None);
        public static FlexValue Pixels(double px) => new(FlexUnit.Pixels, px);
        public static FlexValue Percent(double pct) => new(FlexUnit.Percent, pct);

        public double Resolve(double reference)
        {
            return Unit switch
            {
                FlexUnit.Pixels => Value,
                FlexUnit.Percent => reference * Value / 100,
                _ => 0
            };
        }

        public bool IsAuto => Unit == FlexUnit.Auto;
        public bool IsNone => Unit == FlexUnit.None;
    }

    public enum FlexUnit
    {
        Auto,
        None,
        Pixels,
        Percent
    }

    public enum FlexDirection
    {
        Row,
        Column,
        RowReverse,
        ColumnReverse
    }

    public enum FlexWrap
    {
        NoWrap,
        Wrap,
        WrapReverse
    }

    public enum FlexJustify
    {
        Start,
        End,
        Center,
        SpaceBetween,
        SpaceAround,
        SpaceEvenly
    }

    public enum FlexAlign
    {
        Auto,
        Start,
        End,
        Center,
        Stretch,
        Baseline
    }

    public enum FlexPosition
    {
        Relative,
        Absolute
    }

    /// <summary>
    /// Represents values for four edges (top, right, bottom, left).
    /// </summary>
    public class FlexEdges
    {
        public double Top { get; set; }
        public double Right { get; set; }
        public double Bottom { get; set; }
        public double Left { get; set; }

        public FlexEdges() { }

        public FlexEdges(double all)
        {
            Top = Right = Bottom = Left = all;
        }

        public FlexEdges(double vertical, double horizontal)
        {
            Top = Bottom = vertical;
            Left = Right = horizontal;
        }

        public FlexEdges(double top, double right, double bottom, double left)
        {
            Top = top;
            Right = right;
            Bottom = bottom;
            Left = left;
        }

        public double Horizontal => Left + Right;
        public double Vertical => Top + Bottom;
    }
}
