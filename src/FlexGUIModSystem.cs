using FlexGUI.Config;
using FlexGUI.Dialogs;
using Vintagestory.API.Client;
using Vintagestory.API.Common;

namespace FlexGUI
{
    /// <summary>
    /// Main entry point for the FlexGUI mod.
    /// Provides a reactive/responsive UI framework for Vintage Story.
    /// </summary>
    public class FlexGUIModSystem : ModSystem
    {
        public const string ModId = "flexgui";

        private ICoreClientAPI _capi = null!;
        private ConfigManager _configManager = null!;
        private FlexTestDialog? _testDialog;

        /// <summary>
        /// Gets the configuration manager.
        /// </summary>
        public ConfigManager ConfigManager => _configManager;

        /// <summary>
        /// Gets the client API.
        /// </summary>
        public ICoreClientAPI ClientAPI => _capi;

        public override bool ShouldLoad(EnumAppSide side)
        {
            // Client-side only mod
            return side == EnumAppSide.Client;
        }

        public override void StartClientSide(ICoreClientAPI api)
        {
            _capi = api;

            // Initialize configuration
            _configManager = new ConfigManager(api);
            _configManager.Load();

            // Register chat commands
            RegisterCommands();

            // Register hotkeys
            RegisterHotkeys();

            api.Logger.Notification("[FlexGUI] Mod loaded successfully.");
        }

        private void RegisterCommands()
        {
            // Main FlexGUI command
            _capi.ChatCommands
                .Create("flexgui")
                .WithDescription("FlexGUI mod commands")
                .WithAlias("fg")
                .BeginSubCommand("test")
                    .WithDescription("Open the FlexGUI test dialog")
                    .HandleWith(args =>
                    {
                        ToggleTestDialog();
                        return TextCommandResult.Success("FlexGUI test dialog toggled.");
                    })
                .EndSubCommand()
                .BeginSubCommand("config")
                    .WithDescription("Open the configuration dialog")
                    .HandleWith(args =>
                    {
                        // TODO: Implement config dialog
                        return TextCommandResult.Success("Config dialog not yet implemented.");
                    })
                .EndSubCommand()
                .BeginSubCommand("scale")
                    .WithDescription("Set the global UI scale")
                    .WithArgs(_capi.ChatCommands.Parsers.Float("scale"))
                    .HandleWith(args =>
                    {
                        float scale = (float)args.Parsers[0].GetValue();
                        if (scale < 0.5f || scale > 3.0f)
                        {
                            return TextCommandResult.Error("Scale must be between 0.5 and 3.0");
                        }

                        _configManager.Update(c => c.GlobalScale = scale);
                        return TextCommandResult.Success($"Global scale set to {scale:F2}x");
                    })
                .EndSubCommand()
                .BeginSubCommand("reset")
                    .WithDescription("Reset all saved positions and sizes")
                    .HandleWith(args =>
                    {
                        _configManager.Update(c => c.SavedStates.Clear());
                        return TextCommandResult.Success("All saved positions reset.");
                    })
                .EndSubCommand()
                .BeginSubCommand("info")
                    .WithDescription("Show FlexGUI information")
                    .HandleWith(args =>
                    {
                        var config = _configManager.Config;
                        var info = $"FlexGUI v0.1.0\n" +
                                   $"  Global Scale: {config.GlobalScale:F2}x\n" +
                                   $"  Responsive: {config.EnableResponsiveScaling}\n" +
                                   $"  Resizable: {config.AllowResize}\n" +
                                   $"  Saved states: {config.SavedStates.Count}";
                        return TextCommandResult.Success(info);
                    })
                .EndSubCommand();

            // Shortcut command for test dialog
            _capi.ChatCommands
                .Create("flextest")
                .WithDescription("Open the FlexGUI test dialog (shortcut)")
                .HandleWith(args =>
                {
                    ToggleTestDialog();
                    return TextCommandResult.Success();
                });
        }

        private void RegisterHotkeys()
        {
            // Register hotkey for test dialog
            _capi.Input.RegisterHotKey(
                "flexguitest",
                "Toggle FlexGUI Test Dialog",
                GlKeys.F8,
                HotkeyType.GUIOrOtherControls,
                altPressed: true
            );

            _capi.Input.SetHotKeyHandler("flexguitest", _ =>
            {
                ToggleTestDialog();
                return true;
            });
        }

        private void ToggleTestDialog()
        {
            if (_testDialog == null)
            {
                _testDialog = new FlexTestDialog(_capi, _configManager);
            }

            if (_testDialog.IsOpened())
            {
                _testDialog.TryClose();
            }
            else
            {
                _testDialog.TryOpen();
            }
        }

        public override void Dispose()
        {
            _testDialog?.Dispose();
            _configManager?.Save();
            base.Dispose();
        }
    }
}
