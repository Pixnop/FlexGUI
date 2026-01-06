using System;
using Cairo;
using FlexGUI.Core;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace FlexGUI.Elements
{
    /// <summary>
    /// An image element that maintains aspect ratio while scaling.
    /// </summary>
    public class FlexImage : FlexElement
    {
        private LoadedTexture? _texture;
        private bool _textureLoaded = false;

        /// <summary>
        /// Path to the image asset.
        /// </summary>
        public AssetLocation? ImagePath { get; set; }

        /// <summary>
        /// Original image width.
        /// </summary>
        public int OriginalWidth { get; private set; }

        /// <summary>
        /// Original image height.
        /// </summary>
        public int OriginalHeight { get; private set; }

        /// <summary>
        /// How to fit the image within bounds.
        /// </summary>
        public ImageFit Fit { get; set; } = ImageFit.Contain;

        /// <summary>
        /// Horizontal alignment within bounds.
        /// </summary>
        public FlexAlign HorizontalAlign { get; set; } = FlexAlign.Center;

        /// <summary>
        /// Vertical alignment within bounds.
        /// </summary>
        public FlexAlign VerticalAlign { get; set; } = FlexAlign.Center;

        /// <summary>
        /// Whether to use alpha channel.
        /// </summary>
        public bool UseAlpha { get; set; } = true;

        /// <summary>
        /// Tint color to apply.
        /// </summary>
        public FlexColor? TintColor { get; set; }

        /// <summary>
        /// Element key for GuiComposer.
        /// </summary>
        public string ElementKey => $"img-{Id}";

        private ICoreClientAPI? _capi;

        public FlexImage(string id) : base(id) { }

        public FlexImage(string id, AssetLocation imagePath) : base(id)
        {
            ImagePath = imagePath;
        }

        public FlexImage(string id, string imagePath) : base(id)
        {
            ImagePath = new AssetLocation(imagePath);
        }

        /// <summary>
        /// Loads the texture from the asset path.
        /// </summary>
        public void LoadTexture(ICoreClientAPI capi)
        {
            _capi = capi;

            if (ImagePath == null || _textureLoaded) return;

            try
            {
                _texture = capi.Gui.LoadSvgWithPadding(ImagePath, 0, 0, 0, null);
                if (_texture != null)
                {
                    OriginalWidth = _texture.Width;
                    OriginalHeight = _texture.Height;
                    _textureLoaded = true;
                }
            }
            catch (Exception ex)
            {
                capi.Logger.Warning($"[FlexGUI] Failed to load image {ImagePath}: {ex.Message}");
            }
        }

        protected override FlexBounds CalculateBounds(FlexBounds availableBounds)
        {
            var bounds = new FlexBounds
            {
                X = availableBounds.X,
                Y = availableBounds.Y
            };

            // Calculate width
            if (!Layout.Width.IsAuto)
            {
                bounds.Width = Layout.Width.Resolve(availableBounds.Width);
            }
            else if (_textureLoaded)
            {
                bounds.Width = OriginalWidth * Style.Scale;
            }
            else
            {
                bounds.Width = availableBounds.Width;
            }

            // Calculate height
            if (!Layout.Height.IsAuto)
            {
                bounds.Height = Layout.Height.Resolve(availableBounds.Height);
            }
            else if (_textureLoaded)
            {
                bounds.Height = OriginalHeight * Style.Scale;
            }
            else
            {
                bounds.Height = availableBounds.Height;
            }

            // Apply min/max constraints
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

        /// <summary>
        /// Calculates the actual rendered size and position based on fit mode.
        /// </summary>
        public (double x, double y, double width, double height) GetRenderedBounds()
        {
            if (!_textureLoaded || OriginalWidth == 0 || OriginalHeight == 0)
            {
                return (ComputedBounds.X, ComputedBounds.Y, ComputedBounds.Width, ComputedBounds.Height);
            }

            double containerWidth = ComputedBounds.Width;
            double containerHeight = ComputedBounds.Height;
            double aspectRatio = (double)OriginalWidth / OriginalHeight;

            double renderWidth, renderHeight;

            switch (Fit)
            {
                case ImageFit.Fill:
                    renderWidth = containerWidth;
                    renderHeight = containerHeight;
                    break;

                case ImageFit.Contain:
                    if (containerWidth / containerHeight > aspectRatio)
                    {
                        renderHeight = containerHeight;
                        renderWidth = renderHeight * aspectRatio;
                    }
                    else
                    {
                        renderWidth = containerWidth;
                        renderHeight = renderWidth / aspectRatio;
                    }
                    break;

                case ImageFit.Cover:
                    if (containerWidth / containerHeight > aspectRatio)
                    {
                        renderWidth = containerWidth;
                        renderHeight = renderWidth / aspectRatio;
                    }
                    else
                    {
                        renderHeight = containerHeight;
                        renderWidth = renderHeight * aspectRatio;
                    }
                    break;

                case ImageFit.None:
                    renderWidth = OriginalWidth;
                    renderHeight = OriginalHeight;
                    break;

                default:
                    renderWidth = containerWidth;
                    renderHeight = containerHeight;
                    break;
            }

            // Calculate position based on alignment
            double x = ComputedBounds.X;
            double y = ComputedBounds.Y;

            switch (HorizontalAlign)
            {
                case FlexAlign.Center:
                    x += (containerWidth - renderWidth) / 2;
                    break;
                case FlexAlign.End:
                    x += containerWidth - renderWidth;
                    break;
            }

            switch (VerticalAlign)
            {
                case FlexAlign.Center:
                    y += (containerHeight - renderHeight) / 2;
                    break;
                case FlexAlign.End:
                    y += containerHeight - renderHeight;
                    break;
            }

            return (x, y, renderWidth, renderHeight);
        }

        public override void Render(GuiComposer composer)
        {
            if (!_textureLoaded || _texture == null) return;

            var (x, y, width, height) = GetRenderedBounds();
            var renderBounds = ElementBounds.Fixed(x, y, width, height);

            // Use AddDynamicCustomDraw for texture rendering with update callback
            composer.AddDynamicCustomDraw(renderBounds, OnRenderImage, ElementKey);
        }

        private void OnRenderImage(Cairo.Context ctx, Cairo.ImageSurface surface, ElementBounds currentBounds)
        {
            if (_texture == null || _capi == null) return;

            var (x, y, width, height) = GetRenderedBounds();

            // Use Blit to draw the texture using Cairo
            // The actual drawing is handled by VS's internal texture rendering
            _capi.Render.Render2DTexture(
                _texture.TextureId,
                (float)x,
                (float)y,
                (float)width,
                (float)height
            );
        }

        /// <summary>
        /// Releases the loaded texture resources.
        /// </summary>
        public void Dispose()
        {
            _texture?.Dispose();
            _texture = null;
            _textureLoaded = false;
        }
    }

    /// <summary>
    /// How to fit an image within its bounds.
    /// </summary>
    public enum ImageFit
    {
        /// <summary>
        /// Stretch to fill entire bounds (may distort).
        /// </summary>
        Fill,

        /// <summary>
        /// Scale to fit within bounds (maintains aspect ratio).
        /// </summary>
        Contain,

        /// <summary>
        /// Scale to cover entire bounds (may crop).
        /// </summary>
        Cover,

        /// <summary>
        /// Use original size (may overflow).
        /// </summary>
        None
    }
}
