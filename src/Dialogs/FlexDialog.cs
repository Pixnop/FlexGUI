using System;
using FlexGUI.Config;
using FlexGUI.Core;
using Vintagestory.API.Client;

namespace FlexGUI.Dialogs
{
    /// <summary>
    /// Base class for FlexGUI dialogs with resizing and responsive layout support.
    /// </summary>
    public abstract class FlexDialog : GuiDialog, IResizable
    {
        protected FlexContainer RootContainer { get; }
        protected ConfigManager ConfigManager { get; }

        private bool _isResizing;
        private ResizeHandle _currentHandle;
        private double _resizeStartX, _resizeStartY;
        private FlexBounds _resizeStartBounds = null!;
        private string _originalCursor = "normal";

        #region IResizable Implementation

        public bool IsResizable { get; set; } = true;
        public (double MinWidth, double MinHeight) MinSize { get; set; } = (200, 100);
        public (double MaxWidth, double MaxHeight) MaxSize { get; set; } = (2000, 2000);
        public ResizeHandles AllowedHandles { get; set; } = ResizeHandles.All;
        public double HandleSize { get; set; } = 10;

        public event Action<ResizeEventArgs>? OnResizeStart;
        public event Action<ResizeEventArgs>? OnResize;
        public event Action<ResizeEventArgs>? OnResizeEnd;

        #endregion

        protected FlexDialog(ICoreClientAPI capi, ConfigManager configManager, string dialogId)
            : base(capi)
        {
            ConfigManager = configManager;
            RootContainer = new FlexContainer(dialogId);

            // Load saved state if available
            var savedState = configManager.GetElementState(dialogId);
            if (savedState != null && savedState.Width > 0 && savedState.Height > 0)
            {
                RootContainer.ComputedBounds.X = savedState.X;
                RootContainer.ComputedBounds.Y = savedState.Y;
                RootContainer.ComputedBounds.Width = savedState.Width;
                RootContainer.ComputedBounds.Height = savedState.Height;
            }
        }

        public override string ToggleKeyCombinationCode => null!;

        /// <summary>
        /// Builds the dialog content. Override to add custom elements.
        /// </summary>
        protected abstract void BuildContent();

        /// <summary>
        /// Gets the initial bounds for the dialog.
        /// </summary>
        protected virtual FlexBounds GetInitialBounds()
        {
            var screenWidth = capi.Render.FrameWidth;
            var screenHeight = capi.Render.FrameHeight;

            return new FlexBounds(
                screenWidth / 2 - 200,
                screenHeight / 2 - 150,
                400,
                300
            );
        }

        public override void OnGuiOpened()
        {
            base.OnGuiOpened();
            BuildContent();
            ComposeDialog();
        }

        protected virtual void ComposeDialog()
        {
            // Use saved bounds or get initial
            FlexBounds bounds;
            if (RootContainer.ComputedBounds.Width > 0 && RootContainer.ComputedBounds.Height > 0)
            {
                bounds = RootContainer.ComputedBounds;
            }
            else
            {
                bounds = GetInitialBounds();
                RootContainer.ComputedBounds.X = bounds.X;
                RootContainer.ComputedBounds.Y = bounds.Y;
                RootContainer.ComputedBounds.Width = bounds.Width;
                RootContainer.ComputedBounds.Height = bounds.Height;
            }

            var availableBounds = new FlexBounds(0, 0, capi.Render.FrameWidth, capi.Render.FrameHeight);
            RootContainer.ComputeLayout(availableBounds);

            var elementBounds = ElementBounds.Fixed(bounds.X, bounds.Y, bounds.Width, bounds.Height);

            var contentBounds = ElementBounds.Fixed(0, 35, bounds.Width, bounds.Height - 35)
                .WithFixedPadding(10);

            SingleComposer = capi.Gui.CreateCompo(RootContainer.Id, elementBounds)
                .AddShadedDialogBG(ElementBounds.Fill, true)
                .AddDialogTitleBar(GetDialogTitle(), OnTitleBarClose)
                .BeginChildElements(contentBounds);

            // Render FlexGUI elements
            RenderContent(SingleComposer);

            SingleComposer.EndChildElements();

            // Add resize indicator if resizable
            if (IsResizable)
            {
                AddResizeIndicator(SingleComposer, bounds);
            }

            SingleComposer.Compose();
        }

        /// <summary>
        /// Renders the dialog content. Override for custom rendering.
        /// </summary>
        protected virtual void RenderContent(GuiComposer composer)
        {
            RootContainer.Render(composer);
        }

        /// <summary>
        /// Adds a visual resize indicator in the bottom-right corner.
        /// </summary>
        private void AddResizeIndicator(GuiComposer composer, FlexBounds bounds)
        {
            // Small grip indicator in bottom-right corner
            var gripBounds = ElementBounds.Fixed(
                bounds.Width - 15,
                bounds.Height - 15,
                12,
                12
            );

            composer.AddStaticCustomDraw(gripBounds, (ctx, surface, elementBounds) =>
            {
                // Draw diagonal lines to indicate resize grip
                double x = elementBounds.drawX;
                double y = elementBounds.drawY;
                double w = elementBounds.InnerWidth;
                double h = elementBounds.InnerHeight;

                ctx.SetSourceRGBA(0.6, 0.6, 0.6, 0.5);
                ctx.LineWidth = 1;

                // Draw 3 diagonal lines
                for (int i = 0; i < 3; i++)
                {
                    double offset = i * 4;
                    ctx.MoveTo(x + w - offset, y + h);
                    ctx.LineTo(x + w, y + h - offset);
                    ctx.Stroke();
                }
            });
        }

        protected abstract string GetDialogTitle();

        protected virtual void OnTitleBarClose()
        {
            TryClose();
        }

        public override void OnGuiClosed()
        {
            base.OnGuiClosed();
            SaveState();
        }

        /// <summary>
        /// Saves the current dialog state.
        /// </summary>
        protected void SaveState()
        {
            if (ConfigManager.Config.RememberPositions || ConfigManager.Config.RememberSizes)
            {
                var state = new ElementState
                {
                    X = RootContainer.ComputedBounds.X,
                    Y = RootContainer.ComputedBounds.Y,
                    Width = RootContainer.ComputedBounds.Width,
                    Height = RootContainer.ComputedBounds.Height
                };
                ConfigManager.SaveElementState(RootContainer.Id, state);
            }
        }

        #region Mouse Event Handling

        public override void OnMouseDown(MouseEvent args)
        {
            if (!IsResizable || _isResizing)
            {
                base.OnMouseDown(args);
                return;
            }

            var handle = GetHandleAt(args.X, args.Y);
            if (handle != null)
            {
                StartResize(handle.Value, args.X, args.Y);
                args.Handled = true;
                return;
            }

            base.OnMouseDown(args);
        }

        public override void OnMouseUp(MouseEvent args)
        {
            if (_isResizing)
            {
                EndResize();
                args.Handled = true;
                return;
            }

            base.OnMouseUp(args);
        }

        public override void OnMouseMove(MouseEvent args)
        {
            if (_isResizing)
            {
                UpdateResize(args.X, args.Y);
                args.Handled = true;
                return;
            }

            // Update cursor based on handle hover
            if (IsResizable)
            {
                var handle = GetHandleAt(args.X, args.Y);
                UpdateCursor(handle);
            }

            base.OnMouseMove(args);
        }

        private void UpdateCursor(ResizeHandle? handle)
        {
            string cursor = handle switch
            {
                ResizeHandle.Top or ResizeHandle.Bottom => "ns-resize",
                ResizeHandle.Left or ResizeHandle.Right => "ew-resize",
                ResizeHandle.TopLeft or ResizeHandle.BottomRight => "nwse-resize",
                ResizeHandle.TopRight or ResizeHandle.BottomLeft => "nesw-resize",
                _ => "normal"
            };

            // Note: Vintage Story may not support custom cursors directly
            // This is a placeholder for when/if cursor support is available
            if (SingleComposer != null)
            {
                SingleComposer.MouseOverCursor = cursor;
            }
        }

        #endregion

        #region Resize Handling

        public void StartResize(ResizeHandle handle, double mouseX, double mouseY)
        {
            if (!IsResizable) return;

            _isResizing = true;
            _currentHandle = handle;
            _resizeStartX = mouseX;
            _resizeStartY = mouseY;
            _resizeStartBounds = RootContainer.ComputedBounds.Clone();

            OnResizeStart?.Invoke(new ResizeEventArgs
            {
                Handle = handle,
                OldBounds = _resizeStartBounds,
                NewBounds = _resizeStartBounds
            });
        }

        public void UpdateResize(double mouseX, double mouseY)
        {
            if (!_isResizing) return;

            double deltaX = mouseX - _resizeStartX;
            double deltaY = mouseY - _resizeStartY;

            var newBounds = _resizeStartBounds.Clone();

            // Apply delta based on handle
            switch (_currentHandle)
            {
                case ResizeHandle.Right:
                    newBounds.Width = _resizeStartBounds.Width + deltaX;
                    break;
                case ResizeHandle.Bottom:
                    newBounds.Height = _resizeStartBounds.Height + deltaY;
                    break;
                case ResizeHandle.Left:
                    newBounds.X = _resizeStartBounds.X + deltaX;
                    newBounds.Width = _resizeStartBounds.Width - deltaX;
                    break;
                case ResizeHandle.Top:
                    newBounds.Y = _resizeStartBounds.Y + deltaY;
                    newBounds.Height = _resizeStartBounds.Height - deltaY;
                    break;
                case ResizeHandle.BottomRight:
                    newBounds.Width = _resizeStartBounds.Width + deltaX;
                    newBounds.Height = _resizeStartBounds.Height + deltaY;
                    break;
                case ResizeHandle.BottomLeft:
                    newBounds.X = _resizeStartBounds.X + deltaX;
                    newBounds.Width = _resizeStartBounds.Width - deltaX;
                    newBounds.Height = _resizeStartBounds.Height + deltaY;
                    break;
                case ResizeHandle.TopRight:
                    newBounds.Y = _resizeStartBounds.Y + deltaY;
                    newBounds.Width = _resizeStartBounds.Width + deltaX;
                    newBounds.Height = _resizeStartBounds.Height - deltaY;
                    break;
                case ResizeHandle.TopLeft:
                    newBounds.X = _resizeStartBounds.X + deltaX;
                    newBounds.Y = _resizeStartBounds.Y + deltaY;
                    newBounds.Width = _resizeStartBounds.Width - deltaX;
                    newBounds.Height = _resizeStartBounds.Height - deltaY;
                    break;
            }

            // Apply constraints
            double constrainedWidth = Math.Clamp(newBounds.Width, MinSize.MinWidth, MaxSize.MaxWidth);
            double constrainedHeight = Math.Clamp(newBounds.Height, MinSize.MinHeight, MaxSize.MaxHeight);

            // Adjust position if width/height was constrained on left/top handles
            if (_currentHandle == ResizeHandle.Left || _currentHandle == ResizeHandle.TopLeft ||
                _currentHandle == ResizeHandle.BottomLeft)
            {
                if (constrainedWidth != newBounds.Width)
                {
                    newBounds.X = _resizeStartBounds.X + _resizeStartBounds.Width - constrainedWidth;
                }
            }

            if (_currentHandle == ResizeHandle.Top || _currentHandle == ResizeHandle.TopLeft ||
                _currentHandle == ResizeHandle.TopRight)
            {
                if (constrainedHeight != newBounds.Height)
                {
                    newBounds.Y = _resizeStartBounds.Y + _resizeStartBounds.Height - constrainedHeight;
                }
            }

            newBounds.Width = constrainedWidth;
            newBounds.Height = constrainedHeight;

            // Ensure dialog stays on screen
            var screenWidth = capi.Render.FrameWidth;
            var screenHeight = capi.Render.FrameHeight;
            newBounds.X = Math.Clamp(newBounds.X, 0, screenWidth - 100);
            newBounds.Y = Math.Clamp(newBounds.Y, 0, screenHeight - 50);

            // Update bounds
            RootContainer.ComputedBounds.X = newBounds.X;
            RootContainer.ComputedBounds.Y = newBounds.Y;
            RootContainer.ComputedBounds.Width = newBounds.Width;
            RootContainer.ComputedBounds.Height = newBounds.Height;

            OnResize?.Invoke(new ResizeEventArgs
            {
                Handle = _currentHandle,
                OldBounds = _resizeStartBounds,
                NewBounds = newBounds,
                DeltaX = deltaX,
                DeltaY = deltaY
            });

            // Recompose dialog
            BuildContent();
            ComposeDialog();
        }

        public void EndResize()
        {
            if (!_isResizing) return;

            _isResizing = false;

            OnResizeEnd?.Invoke(new ResizeEventArgs
            {
                Handle = _currentHandle,
                OldBounds = _resizeStartBounds,
                NewBounds = RootContainer.ComputedBounds
            });

            // Save state after resize
            SaveState();
        }

        public ResizeHandle? GetHandleAt(double x, double y)
        {
            if (!IsResizable) return null;

            var bounds = RootContainer.ComputedBounds;
            double hs = HandleSize;

            // Check corners first (higher priority)
            if (AllowedHandles.HasFlag(ResizeHandles.BottomRight) &&
                x >= bounds.Right - hs && x <= bounds.Right &&
                y >= bounds.Bottom - hs && y <= bounds.Bottom)
                return ResizeHandle.BottomRight;

            if (AllowedHandles.HasFlag(ResizeHandles.BottomLeft) &&
                x >= bounds.X && x <= bounds.X + hs &&
                y >= bounds.Bottom - hs && y <= bounds.Bottom)
                return ResizeHandle.BottomLeft;

            if (AllowedHandles.HasFlag(ResizeHandles.TopRight) &&
                x >= bounds.Right - hs && x <= bounds.Right &&
                y >= bounds.Y && y <= bounds.Y + hs)
                return ResizeHandle.TopRight;

            if (AllowedHandles.HasFlag(ResizeHandles.TopLeft) &&
                x >= bounds.X && x <= bounds.X + hs &&
                y >= bounds.Y && y <= bounds.Y + hs)
                return ResizeHandle.TopLeft;

            // Check edges
            if (AllowedHandles.HasFlag(ResizeHandles.Right) &&
                x >= bounds.Right - hs && x <= bounds.Right &&
                y >= bounds.Y + hs && y <= bounds.Bottom - hs)
                return ResizeHandle.Right;

            if (AllowedHandles.HasFlag(ResizeHandles.Bottom) &&
                x >= bounds.X + hs && x <= bounds.Right - hs &&
                y >= bounds.Bottom - hs && y <= bounds.Bottom)
                return ResizeHandle.Bottom;

            if (AllowedHandles.HasFlag(ResizeHandles.Left) &&
                x >= bounds.X && x <= bounds.X + hs &&
                y >= bounds.Y + hs && y <= bounds.Bottom - hs)
                return ResizeHandle.Left;

            if (AllowedHandles.HasFlag(ResizeHandles.Top) &&
                x >= bounds.X + hs && x <= bounds.Right - hs &&
                y >= bounds.Y && y <= bounds.Y + hs)
                return ResizeHandle.Top;

            return null;
        }

        #endregion
    }
}
