namespace FlexGUI.Core
{
    /// <summary>
    /// Represents computed bounds for a FlexElement.
    /// All values are in pixels unless otherwise specified.
    /// </summary>
    public class FlexBounds
    {
        /// <summary>
        /// X position relative to parent.
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Y position relative to parent.
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Width of the element.
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Height of the element.
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Absolute X position on screen.
        /// </summary>
        public double AbsoluteX { get; set; }

        /// <summary>
        /// Absolute Y position on screen.
        /// </summary>
        public double AbsoluteY { get; set; }

        /// <summary>
        /// Content area (excluding padding).
        /// </summary>
        public double ContentWidth => Width - PaddingLeft - PaddingRight;
        public double ContentHeight => Height - PaddingTop - PaddingBottom;

        /// <summary>
        /// Padding values.
        /// </summary>
        public double PaddingTop { get; set; }
        public double PaddingRight { get; set; }
        public double PaddingBottom { get; set; }
        public double PaddingLeft { get; set; }

        /// <summary>
        /// Right edge position.
        /// </summary>
        public double Right => X + Width;

        /// <summary>
        /// Bottom edge position.
        /// </summary>
        public double Bottom => Y + Height;

        /// <summary>
        /// Center X position.
        /// </summary>
        public double CenterX => X + Width / 2;

        /// <summary>
        /// Center Y position.
        /// </summary>
        public double CenterY => Y + Height / 2;

        #region Constructors

        public FlexBounds() { }

        public FlexBounds(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Checks if a point is inside these bounds.
        /// </summary>
        public bool Contains(double px, double py)
        {
            return px >= X && px <= Right && py >= Y && py <= Bottom;
        }

        /// <summary>
        /// Checks if these bounds intersect with another.
        /// </summary>
        public bool Intersects(FlexBounds other)
        {
            return X < other.Right && Right > other.X &&
                   Y < other.Bottom && Bottom > other.Y;
        }

        /// <summary>
        /// Creates a copy with padding applied inward.
        /// </summary>
        public FlexBounds WithPadding(double padding)
        {
            return new FlexBounds(
                X + padding,
                Y + padding,
                Width - padding * 2,
                Height - padding * 2
            );
        }

        /// <summary>
        /// Creates a copy of these bounds.
        /// </summary>
        public FlexBounds Clone()
        {
            return new FlexBounds
            {
                X = X,
                Y = Y,
                Width = Width,
                Height = Height,
                AbsoluteX = AbsoluteX,
                AbsoluteY = AbsoluteY,
                PaddingTop = PaddingTop,
                PaddingRight = PaddingRight,
                PaddingBottom = PaddingBottom,
                PaddingLeft = PaddingLeft
            };
        }

        #endregion
    }
}
