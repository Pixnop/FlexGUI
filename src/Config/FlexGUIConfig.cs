using System.Collections.Generic;

namespace FlexGUI.Config
{
    /// <summary>
    /// Configuration for the FlexGUI mod.
    /// Persisted to JSON for user customization.
    /// </summary>
    public class FlexGUIConfig
    {
        /// <summary>
        /// Global UI scale multiplier.
        /// </summary>
        public float GlobalScale { get; set; } = 1.0f;

        /// <summary>
        /// Whether to enable responsive scaling based on resolution.
        /// </summary>
        public bool EnableResponsiveScaling { get; set; } = true;

        /// <summary>
        /// Reference resolution for scaling calculations.
        /// </summary>
        public Resolution ReferenceResolution { get; set; } = new() { Width = 1920, Height = 1080 };

        /// <summary>
        /// Minimum scale factor to apply.
        /// </summary>
        public float MinScale { get; set; } = 0.5f;

        /// <summary>
        /// Maximum scale factor to apply.
        /// </summary>
        public float MaxScale { get; set; } = 2.0f;

        /// <summary>
        /// Whether to allow resizing of UI elements.
        /// </summary>
        public bool AllowResize { get; set; } = true;

        /// <summary>
        /// Whether to remember element positions between sessions.
        /// </summary>
        public bool RememberPositions { get; set; } = true;

        /// <summary>
        /// Whether to remember element sizes between sessions.
        /// </summary>
        public bool RememberSizes { get; set; } = true;

        /// <summary>
        /// Saved element positions and sizes.
        /// </summary>
        public Dictionary<string, ElementState> SavedStates { get; set; } = new();

        /// <summary>
        /// Theme configuration.
        /// </summary>
        public ThemeConfig Theme { get; set; } = new();

        /// <summary>
        /// Per-element configuration overrides.
        /// </summary>
        public Dictionary<string, ElementConfig> ElementOverrides { get; set; } = new();
    }

    /// <summary>
    /// Screen resolution.
    /// </summary>
    public class Resolution
    {
        public int Width { get; set; }
        public int Height { get; set; }
    }

    /// <summary>
    /// Persisted state for an element.
    /// </summary>
    public class ElementState
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public bool IsMinimized { get; set; }
    }

    /// <summary>
    /// Theme configuration.
    /// </summary>
    public class ThemeConfig
    {
        /// <summary>
        /// Selected theme name ("vanilla", "dark", "light", or custom).
        /// </summary>
        public string ThemeName { get; set; } = "vanilla";

        /// <summary>
        /// Custom background opacity (0.0 to 1.0).
        /// </summary>
        public float BackgroundOpacity { get; set; } = 0.9f;

        /// <summary>
        /// Whether to use blur effect on backgrounds.
        /// </summary>
        public bool EnableBackgroundBlur { get; set; } = true;

        /// <summary>
        /// Border style ("none", "thin", "thick").
        /// </summary>
        public string BorderStyle { get; set; } = "thin";
    }

    /// <summary>
    /// Per-element configuration.
    /// </summary>
    public class ElementConfig
    {
        /// <summary>
        /// Scale override for this element.
        /// </summary>
        public float? Scale { get; set; }

        /// <summary>
        /// Whether this element is enabled.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Custom minimum size.
        /// </summary>
        public Resolution? MinSize { get; set; }

        /// <summary>
        /// Custom maximum size.
        /// </summary>
        public Resolution? MaxSize { get; set; }
    }
}
