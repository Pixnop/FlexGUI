using System;
using System.IO;
using Newtonsoft.Json;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace FlexGUI.Config
{
    /// <summary>
    /// Manages loading and saving of FlexGUI configuration.
    /// </summary>
    public class ConfigManager
    {
        private const string ConfigFileName = "flexgui-config.json";

        private readonly ICoreClientAPI _capi;
        private FlexGUIConfig _config = null!;

        public FlexGUIConfig Config => _config;

        /// <summary>
        /// Fired when configuration changes.
        /// </summary>
        public event Action<FlexGUIConfig>? OnConfigChanged;

        public ConfigManager(ICoreClientAPI capi)
        {
            _capi = capi;
        }

        /// <summary>
        /// Loads configuration from file or creates default.
        /// </summary>
        public void Load()
        {
            try
            {
                var path = GetConfigPath();
                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path);
                    _config = JsonConvert.DeserializeObject<FlexGUIConfig>(json) ?? new FlexGUIConfig();
                    _capi.Logger.Notification("[FlexGUI] Configuration loaded.");
                }
                else
                {
                    _config = new FlexGUIConfig();
                    Save();
                    _capi.Logger.Notification("[FlexGUI] Default configuration created.");
                }
            }
            catch (Exception ex)
            {
                _capi.Logger.Error($"[FlexGUI] Failed to load configuration: {ex.Message}");
                _config = new FlexGUIConfig();
            }
        }

        /// <summary>
        /// Saves current configuration to file.
        /// </summary>
        public void Save()
        {
            try
            {
                var path = GetConfigPath();
                var json = JsonConvert.SerializeObject(_config, Formatting.Indented);
                File.WriteAllText(path, json);
                _capi.Logger.Notification("[FlexGUI] Configuration saved.");
            }
            catch (Exception ex)
            {
                _capi.Logger.Error($"[FlexGUI] Failed to save configuration: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates configuration and notifies listeners.
        /// </summary>
        public void Update(Action<FlexGUIConfig> modifier)
        {
            modifier(_config);
            Save();
            OnConfigChanged?.Invoke(_config);
        }

        /// <summary>
        /// Saves the state of an element.
        /// </summary>
        public void SaveElementState(string elementId, ElementState state)
        {
            _config.SavedStates[elementId] = state;
            Save();
        }

        /// <summary>
        /// Gets the saved state for an element.
        /// </summary>
        public ElementState? GetElementState(string elementId)
        {
            return _config.SavedStates.TryGetValue(elementId, out var state) ? state : null;
        }

        /// <summary>
        /// Calculates the effective scale for an element.
        /// </summary>
        public float GetEffectiveScale(string elementId)
        {
            float scale = _config.GlobalScale;

            // Apply responsive scaling
            if (_config.EnableResponsiveScaling)
            {
                var screenWidth = _capi.Render.FrameWidth;
                var screenHeight = _capi.Render.FrameHeight;
                var refWidth = _config.ReferenceResolution.Width;
                var refHeight = _config.ReferenceResolution.Height;

                // Scale based on the smaller dimension ratio
                float widthRatio = screenWidth / (float)refWidth;
                float heightRatio = screenHeight / (float)refHeight;
                float responsiveScale = Math.Min(widthRatio, heightRatio);

                scale *= responsiveScale;
            }

            // Apply element-specific override
            if (_config.ElementOverrides.TryGetValue(elementId, out var elementConfig) &&
                elementConfig.Scale.HasValue)
            {
                scale *= elementConfig.Scale.Value;
            }

            // Clamp to limits
            return Math.Clamp(scale, _config.MinScale, _config.MaxScale);
        }

        private string GetConfigPath()
        {
            var modConfigDir = Path.Combine(_capi.DataBasePath, "ModConfig");
            if (!Directory.Exists(modConfigDir))
            {
                Directory.CreateDirectory(modConfigDir);
            }
            return Path.Combine(modConfigDir, ConfigFileName);
        }
    }
}
