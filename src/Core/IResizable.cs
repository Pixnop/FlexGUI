using System;

namespace FlexGUI.Core
{
    /// <summary>
    /// Interface for elements that can be resized by the user.
    /// </summary>
    public interface IResizable
    {
        /// <summary>
        /// Whether the element is currently resizable.
        /// </summary>
        bool IsResizable { get; set; }

        /// <summary>
        /// Minimum size constraints.
        /// </summary>
        (double MinWidth, double MinHeight) MinSize { get; set; }

        /// <summary>
        /// Maximum size constraints.
        /// </summary>
        (double MaxWidth, double MaxHeight) MaxSize { get; set; }

        /// <summary>
        /// Which edges/corners can be used to resize.
        /// </summary>
        ResizeHandles AllowedHandles { get; set; }

        /// <summary>
        /// Size of the resize handle hitbox in pixels.
        /// </summary>
        double HandleSize { get; set; }

        /// <summary>
        /// Fired when resize starts.
        /// </summary>
        event Action<ResizeEventArgs>? OnResizeStart;

        /// <summary>
        /// Fired during resize.
        /// </summary>
        event Action<ResizeEventArgs>? OnResize;

        /// <summary>
        /// Fired when resize ends.
        /// </summary>
        event Action<ResizeEventArgs>? OnResizeEnd;

        /// <summary>
        /// Begins a resize operation.
        /// </summary>
        void StartResize(ResizeHandle handle, double mouseX, double mouseY);

        /// <summary>
        /// Updates the resize operation.
        /// </summary>
        void UpdateResize(double mouseX, double mouseY);

        /// <summary>
        /// Ends the resize operation.
        /// </summary>
        void EndResize();

        /// <summary>
        /// Gets the resize handle at the given position.
        /// </summary>
        ResizeHandle? GetHandleAt(double x, double y);
    }

    /// <summary>
    /// Flags for which resize handles are enabled.
    /// </summary>
    [Flags]
    public enum ResizeHandles
    {
        None = 0,
        Top = 1,
        Right = 2,
        Bottom = 4,
        Left = 8,
        TopLeft = 16,
        TopRight = 32,
        BottomRight = 64,
        BottomLeft = 128,
        AllEdges = Top | Right | Bottom | Left,
        AllCorners = TopLeft | TopRight | BottomRight | BottomLeft,
        All = AllEdges | AllCorners
    }

    /// <summary>
    /// Identifies a specific resize handle.
    /// </summary>
    public enum ResizeHandle
    {
        Top,
        Right,
        Bottom,
        Left,
        TopLeft,
        TopRight,
        BottomRight,
        BottomLeft
    }

    /// <summary>
    /// Event args for resize operations.
    /// </summary>
    public class ResizeEventArgs
    {
        public ResizeHandle Handle { get; set; }
        public FlexBounds OldBounds { get; set; } = null!;
        public FlexBounds NewBounds { get; set; } = null!;
        public double DeltaX { get; set; }
        public double DeltaY { get; set; }
    }
}
