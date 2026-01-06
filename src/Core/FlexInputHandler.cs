using System;
using Vintagestory.API.Client;

namespace FlexGUI.Core
{
    /// <summary>
    /// Handles mouse input for resizable dialogs.
    /// </summary>
    public class FlexInputHandler
    {
        private readonly ICoreClientAPI _capi;
        private IResizable? _activeResizable;
        private bool _isResizing;
        private ResizeHandle _currentHandle;

        /// <summary>
        /// Fired when a resize operation starts.
        /// </summary>
        public event Action<IResizable, ResizeHandle>? OnResizeStarted;

        /// <summary>
        /// Fired when a resize operation ends.
        /// </summary>
        public event Action<IResizable>? OnResizeEnded;

        public FlexInputHandler(ICoreClientAPI capi)
        {
            _capi = capi;
        }

        /// <summary>
        /// Checks if a resizable element should start resizing.
        /// </summary>
        public bool TryStartResize(IResizable resizable, double mouseX, double mouseY)
        {
            if (!resizable.IsResizable || _isResizing) return false;

            var handle = resizable.GetHandleAt(mouseX, mouseY);
            if (handle == null) return false;

            _activeResizable = resizable;
            _currentHandle = handle.Value;
            _isResizing = true;

            resizable.StartResize(_currentHandle, mouseX, mouseY);
            OnResizeStarted?.Invoke(resizable, _currentHandle);

            return true;
        }

        /// <summary>
        /// Updates the current resize operation.
        /// </summary>
        public void UpdateResize(double mouseX, double mouseY)
        {
            if (!_isResizing || _activeResizable == null) return;

            _activeResizable.UpdateResize(mouseX, mouseY);
        }

        /// <summary>
        /// Ends the current resize operation.
        /// </summary>
        public void EndResize()
        {
            if (!_isResizing || _activeResizable == null) return;

            _activeResizable.EndResize();
            OnResizeEnded?.Invoke(_activeResizable);

            _activeResizable = null;
            _isResizing = false;
        }

        /// <summary>
        /// Gets the appropriate cursor for the given position.
        /// </summary>
        public string GetCursorForHandle(ResizeHandle? handle)
        {
            if (handle == null) return "normal";

            return handle switch
            {
                ResizeHandle.Top or ResizeHandle.Bottom => "ns-resize",
                ResizeHandle.Left or ResizeHandle.Right => "ew-resize",
                ResizeHandle.TopLeft or ResizeHandle.BottomRight => "nwse-resize",
                ResizeHandle.TopRight or ResizeHandle.BottomLeft => "nesw-resize",
                _ => "normal"
            };
        }

        /// <summary>
        /// Whether a resize operation is currently active.
        /// </summary>
        public bool IsResizing => _isResizing;

        /// <summary>
        /// The currently active resizable element.
        /// </summary>
        public IResizable? ActiveResizable => _activeResizable;
    }
}
