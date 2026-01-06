using FlexGUI.Config;
using Vintagestory.API.Client;

namespace FlexGUI.Dialogs
{
    /// <summary>
    /// Simple test dialog to demonstrate FlexGUI capabilities.
    /// Open with /flextest command.
    /// </summary>
    public class FlexTestDialog : GuiDialog
    {
        private readonly ConfigManager _configManager;
        private int _clickCount = 0;

        // Dialog dimensions
        private double _dialogWidth = 400;
        private double _dialogHeight = 300;

        public FlexTestDialog(ICoreClientAPI capi, ConfigManager configManager) : base(capi)
        {
            _configManager = configManager;

            // Load saved state if available
            var savedState = configManager.GetElementState("flexgui-test");
            if (savedState != null && savedState.Width > 0 && savedState.Height > 0)
            {
                _dialogWidth = savedState.Width;
                _dialogHeight = savedState.Height;
            }
        }

        public override string ToggleKeyCombinationCode => "flexguitest";

        public override void OnGuiOpened()
        {
            base.OnGuiOpened();
            ComposeDialog();
        }

        private void ComposeDialog()
        {
            // Standard VS dialog bounds setup
            var dialogBounds = ElementStdBounds.AutosizedMainDialog.WithAlignment(EnumDialogArea.CenterMiddle);

            var bgBounds = ElementBounds.Fill.WithFixedPadding(GuiStyle.ElementToDialogPadding);
            bgBounds.BothSizing = ElementSizing.FitToChildren;

            var padding = 10.0;
            var lineHeight = 25.0;
            var buttonHeight = 30.0;
            var buttonWidth = 100.0;
            var contentWidth = _dialogWidth - padding * 2;

            // Title
            var titleBounds = ElementBounds.Fixed(0, 0, contentWidth, lineHeight);

            // Description
            var descBounds = ElementBounds.Fixed(0, lineHeight + 10, contentWidth, lineHeight * 2)
                .FixedUnder(titleBounds, 10);

            // Status text
            var statusBounds = ElementBounds.Fixed(0, 0, contentWidth, lineHeight)
                .FixedUnder(descBounds, 15);

            // Info section
            var infoBounds = ElementBounds.Fixed(0, 0, contentWidth, 60)
                .FixedUnder(statusBounds, 15);

            // Button row - centered
            var buttonSpacing = 10.0;
            var totalButtonWidth = buttonWidth * 3 + buttonSpacing * 2;
            var buttonStartX = (contentWidth - totalButtonWidth) / 2;

            var btn1Bounds = ElementBounds.Fixed(buttonStartX, 0, buttonWidth, buttonHeight)
                .FixedUnder(infoBounds, 20);
            var btn2Bounds = ElementBounds.Fixed(buttonStartX + buttonWidth + buttonSpacing, 0, buttonWidth, buttonHeight)
                .FixedUnder(infoBounds, 20);
            var btn3Bounds = ElementBounds.Fixed(buttonStartX + (buttonWidth + buttonSpacing) * 2, 0, buttonWidth, buttonHeight)
                .FixedUnder(infoBounds, 20);

            // Set up parent-child relationships
            bgBounds.WithChildren(titleBounds, descBounds, statusBounds, infoBounds, btn1Bounds, btn2Bounds, btn3Bounds);

            SingleComposer = capi.Gui.CreateCompo("flexgui-test-dialog", dialogBounds)
                .AddShadedDialogBG(bgBounds, true)
                .AddDialogTitleBar("FlexGUI Test Dialog", OnTitleBarClose, null, bgBounds)
                .BeginChildElements(bgBounds)
                    // Title
                    .AddStaticText(
                        "FlexGUI Demo v0.1.0",
                        CairoFont.WhiteSmallishText().WithWeight(Cairo.FontWeight.Bold),
                        titleBounds
                    )
                    // Description
                    .AddStaticText(
                        "This dialog demonstrates the FlexGUI system.\nTry the buttons below!",
                        CairoFont.WhiteDetailText(),
                        descBounds
                    )
                    // Status
                    .AddDynamicText(
                        GetStatusMessage(),
                        CairoFont.WhiteSmallText().WithColor(new double[] { 0.8, 0.8, 0.6, 1.0 }),
                        statusBounds,
                        "statusText"
                    )
                    // Info section with inset background
                    .AddInset(infoBounds, 3)
                    .AddStaticText(
                        $"Settings:\n  Scale: {_configManager.Config.GlobalScale:F2}x",
                        CairoFont.WhiteDetailText(),
                        infoBounds.ForkContainingChild(5, 5, 5, 5)
                    )
                    // Buttons
                    .AddSmallButton("Click Me!", OnClickButton, btn1Bounds)
                    .AddSmallButton("Reset", OnResetButton, btn2Bounds)
                    .AddSmallButton("Close", OnCloseButton, btn3Bounds)
                .EndChildElements()
                .Compose();
        }

        private bool OnClickButton()
        {
            _clickCount++;
            UpdateStatusText();
            capi.Logger.Notification($"[FlexGUI] Button clicked! Count: {_clickCount}");
            return true;
        }

        private bool OnResetButton()
        {
            _clickCount = 0;
            UpdateStatusText();
            return true;
        }

        private bool OnCloseButton()
        {
            TryClose();
            return true;
        }

        private void UpdateStatusText()
        {
            SingleComposer?.GetDynamicText("statusText")?.SetNewText(GetStatusMessage());
        }

        private string GetStatusMessage()
        {
            return $"Clicks: {_clickCount}";
        }

        private void OnTitleBarClose()
        {
            TryClose();
        }

        public override void OnGuiClosed()
        {
            base.OnGuiClosed();
            SaveState();
        }

        private void SaveState()
        {
            if (_configManager.Config.RememberPositions || _configManager.Config.RememberSizes)
            {
                var state = new ElementState
                {
                    X = 0,
                    Y = 0,
                    Width = _dialogWidth,
                    Height = _dialogHeight
                };
                _configManager.SaveElementState("flexgui-test", state);
            }
        }
    }
}
