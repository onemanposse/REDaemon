using Vortice.Mathematics;

using REDaemon.UI.Widgets;
using REDaemon.UI.Resources;
using Font = REDaemon.UI.Resources.Font;

namespace REDaemon
{
    partial class MainForm
    {
        //==================================================================================================
        //  Fonts
        //==================================================================================================

        private Font _titleFont = null!;
        private Font _headingFont = null!;
        private Font _bodyFont = null!;
        private Font _smallFont = null!;


        //==================================================================================================
        //  Resources
        //==================================================================================================

        private ImageSource _applicationEmblem = null!;


        //==================================================================================================
        //  Widgets
        //==================================================================================================

        private PanelWidget _headerPanel = null!;
        private ImageBoxWidget _emblemWidget = null!;
        private LabelWidget _applicationTitle = null!;
        private LabelWidget _applicationSubtitle = null!;

        private PanelWidget _contentPanel = null!;

        // Navigation
        private PanelWidget _navigationPanel = null!;
        private ButtonWidget _gameLibraryButton = null!;
        private ButtonWidget _vrRuntimeButton = null!;
        private ButtonWidget _settingsButton = null!;
        private ButtonWidget _aboutButton = null!;

        // Content pages
        private PanelWidget _gamePagePanel = null!;
        private PanelWidget _vrRuntimePagePanel = null!;
        private PanelWidget _settingsPagePanel = null!;
        private PanelWidget _aboutPagePanel = null!;

        private PanelWidget _activePage = null!;

        // Game library
        private PanelWidget _gameLibraryPanel = null!;
        private GameListWidget _gameList = null!;

        private PanelWidget _detailsPanel = null!;
        private LabelWidget _detailsHeading = null!;
        private LabelWidget _gameTitle = null!;
        private LabelWidget _gameMetadata = null!;
        private ButtonWidget _launchButton = null!;

        // VR runtime
        private LabelWidget _vrRuntimeHeading = null!;
        private LabelWidget _vrRuntimeDescription = null!;

        // Settings
        private LabelWidget _settingsHeading = null!;
        private LabelWidget _settingsDescription = null!;

        // About
        private LabelWidget _aboutHeading = null!;
        private LabelWidget _aboutApplication = null!;
        private LabelWidget _aboutDescription = null!;
        private LabelWidget _aboutCopyright = null!;
        private LabelWidget _aboutFramework = null!;
        private ButtonWidget _aboutFrameworkLink = null!;

        // Status
        private StatusBarWidget _statusBar = null!;


        //==================================================================================================
        //  Methods
        //==================================================================================================

        /// <summary>
        ///     Creates the fonts and initializes the widgets belonging to the main form.
        /// </summary>
        private void InitializeWidgets()
        {
            Program.WriteColor("InitializeWidgets: START", ConsoleColor.Yellow);

            var factory = _renderer.DirectWriteFactory
                ?? throw new InvalidOperationException("The DirectWrite factory is unavailable.");

            _titleFont = new Font(factory, "Segoe UI", 24.0f, FontWeight.SemiBold);
            _headingFont = new Font(factory, "Segoe UI", 16.0f, FontWeight.SemiBold);
            _bodyFont = new Font(factory, "Segoe UI", 12.0f);
            _smallFont = new Font(factory, "Segoe UI", 10.0f);

            // After font creation
            Program.WriteColor("InitializeWidgets: Fonts created", ConsoleColor.Yellow);

            Color4 background = new Color4(0.075f, 0.075f, 0.085f, 1.0f);
            Color4 panelBackground = new Color4(0.105f, 0.105f, 0.12f, 1.0f);
            Color4 foreground = new Color4(0.88f, 0.88f, 0.90f, 1.0f);
            Color4 secondary = new Color4(0.58f, 0.58f, 0.62f, 1.0f);
            Color4 border = new Color4(0.22f, 0.22f, 0.24f, 1.0f);
            Color4 accent = new Color4(0.48f, 0.08f, 0.10f, 1.0f);

            // Header
            string emblemPath = Path.Combine(
                AppContext.BaseDirectory,
                "..\\Assets",
                "REDaemon_Emblem.png");

            if (!File.Exists(emblemPath))
            {
                throw new FileNotFoundException(
                    $"The application emblem image file was not found: {emblemPath}");
            }

            Program.WriteColor($"InitializeWidgets: Loading image from {emblemPath}", ConsoleColor.Yellow);

            _applicationEmblem = new ImageSource(emblemPath);

            // After image loading
            Program.WriteColor("InitializeWidgets: Image loaded", ConsoleColor.Yellow);

            _applicationEmblem.CreateDeviceBitmap(
                _renderer.RenderTarget
                    ?? throw new InvalidOperationException(
                        "The Direct2D render target is unavailable."));

            // After CreateDeviceBitmap
            Program.WriteColor("InitializeWidgets: Device bitmap created", ConsoleColor.Yellow);

            _headerPanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = panelBackground,
                BorderColor = border,
                BorderThickness = 1.0f
            };

            _emblemWidget = new ImageBoxWidget(
                _renderer.Context,
                _applicationEmblem,
                true);

            _applicationTitle = new LabelWidget(
                _renderer.Context,
                "REDaemon",
                _titleFont,
                foreground);

            _applicationSubtitle = new LabelWidget(
                _renderer.Context,
                "VR Management Frontend for REFramework",
                _bodyFont,
                secondary);

            _headerPanel.Children.Add(_emblemWidget);
            _headerPanel.Children.Add(_applicationTitle);
            _headerPanel.Children.Add(_applicationSubtitle);

            // Main content container
            _contentPanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = background,
                BorderColor = PrefabColors.Transparent,
                BorderThickness = 0.0f
            };

            // Navigation
            _navigationPanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = panelBackground,
                BorderColor = border,
                BorderThickness = 1.0f
            };

            _gameLibraryButton = new ButtonWidget(
                _renderer.Context,
                "Game Library",
                _bodyFont);

            _vrRuntimeButton = new ButtonWidget(
                _renderer.Context,
                "VR Runtime",
                _bodyFont);

            _settingsButton = new ButtonWidget(
                _renderer.Context,
                "Settings",
                _bodyFont);

            _aboutButton = new ButtonWidget(
                _renderer.Context,
                "About",
                _bodyFont);

            _gameLibraryButton.Click += (_, _) => ShowPage(_gamePagePanel);
            _vrRuntimeButton.Click += (_, _) => ShowPage(_vrRuntimePagePanel);
            _settingsButton.Click += (_, _) => ShowPage(_settingsPagePanel);
            _aboutButton.Click += (_, _) => ShowPage(_aboutPagePanel);

            _navigationPanel.Children.Add(_gameLibraryButton);
            _navigationPanel.Children.Add(_vrRuntimeButton);
            _navigationPanel.Children.Add(_settingsButton);
            _navigationPanel.Children.Add(_aboutButton);

            // Game library page
            _gamePagePanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = PrefabColors.Transparent,
                BorderColor = PrefabColors.Transparent,
                BorderThickness = 0.0f
            };

            _gameLibraryPanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = panelBackground,
                BorderColor = border,
                BorderThickness = 1.0f
            };

            _gameList = new GameListWidget(_renderer.Context)
            {
                BackgroundColor = panelBackground
            };

            _gameLibraryPanel.Children.Add(_gameList);

            // Game details
            _detailsPanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = panelBackground,
                BorderColor = border,
                BorderThickness = 1.0f
            };

            _detailsHeading = new LabelWidget(
                _renderer.Context,
                "GAME DETAILS",
                _smallFont,
                secondary);

            _gameTitle = new LabelWidget(
                _renderer.Context,
                "No game selected",
                _headingFont,
                foreground);

            _gameMetadata = new LabelWidget(
                _renderer.Context,
                "Select a game from your library.",
                _bodyFont,
                secondary);

            _launchButton = new ButtonWidget(
                _renderer.Context,
                "Launch",
                _bodyFont)
            {
                BackgroundColor = accent,
                ForegroundColor = foreground,
                BorderColor = border,
                Enabled = false
            };

            _detailsPanel.Children.Add(_detailsHeading);
            _detailsPanel.Children.Add(_gameTitle);
            _detailsPanel.Children.Add(_gameMetadata);
            _detailsPanel.Children.Add(_launchButton);

            _gamePagePanel.Children.Add(_gameLibraryPanel);
            _gamePagePanel.Children.Add(_detailsPanel);

            // VR runtime page
            _vrRuntimePagePanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = panelBackground,
                BorderColor = border,
                BorderThickness = 1.0f
            };

            _vrRuntimeHeading = new LabelWidget(
                _renderer.Context,
                "VR RUNTIME",
                _headingFont,
                foreground);

            _vrRuntimeDescription = new LabelWidget(
                _renderer.Context,
                "Configure and manage the VR runtime used by REDaemon.",
                _bodyFont,
                secondary);

            _vrRuntimePagePanel.Children.Add(_vrRuntimeHeading);
            _vrRuntimePagePanel.Children.Add(_vrRuntimeDescription);

            // Settings page
            _settingsPagePanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = panelBackground,
                BorderColor = border,
                BorderThickness = 1.0f
            };

            _settingsHeading = new LabelWidget(
                _renderer.Context,
                "SETTINGS",
                _headingFont,
                foreground);

            _settingsDescription = new LabelWidget(
                _renderer.Context,
                "Configure REDaemon application preferences.",
                _bodyFont,
                secondary);

            _settingsPagePanel.Children.Add(_settingsHeading);
            _settingsPagePanel.Children.Add(_settingsDescription);

            // About page
            _aboutPagePanel = new PanelWidget(_renderer.Context)
            {
                BackgroundColor = panelBackground,
                BorderColor = border,
                BorderThickness = 1.0f
            };

            _aboutHeading = new LabelWidget(
                _renderer.Context,
                "ABOUT REDAEMON",
                _headingFont,
                foreground);

            _aboutApplication = new LabelWidget(
                _renderer.Context,
                "REDaemon",
                _titleFont,
                foreground);

            _aboutDescription = new LabelWidget(
                _renderer.Context,
                "VR Management Frontend for REFramework",
                _bodyFont,
                secondary);

            _aboutCopyright = new LabelWidget(
                _renderer.Context,
                "Copyright © 2026 by Indigo Exchange and Aether Nova",
                _smallFont,
                secondary);

            _aboutFramework = new LabelWidget(
                _renderer.Context,
                "Third-party framework",
                _bodyFont,
                foreground);

            _aboutFrameworkLink = new ButtonWidget(
                _renderer.Context,
                "REFramework by praydog",
                _bodyFont)
            {
                BackgroundColor = PrefabColors.Transparent,
                ForegroundColor = foreground,
                BorderColor = PrefabColors.Transparent,
                BorderThickness = 0.0f
            };

            _aboutFrameworkLink.Click += (_, _) =>
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/praydog/REFramework",
                    UseShellExecute = true
                });
            };

            _aboutPagePanel.Children.Add(_aboutHeading);
            _aboutPagePanel.Children.Add(_aboutApplication);
            _aboutPagePanel.Children.Add(_aboutDescription);
            _aboutPagePanel.Children.Add(_aboutCopyright);
            _aboutPagePanel.Children.Add(_aboutFramework);
            _aboutPagePanel.Children.Add(_aboutFrameworkLink);

            // Add content pages
            _contentPanel.Children.Add(_navigationPanel);
            _contentPanel.Children.Add(_gamePagePanel);
            _contentPanel.Children.Add(_vrRuntimePagePanel);
            _contentPanel.Children.Add(_settingsPagePanel);
            _contentPanel.Children.Add(_aboutPagePanel);

            // Status bar
            _statusBar = new StatusBarWidget(_renderer.Context)
            {
                Status = "Ready",
                ZoomLevel = 100,
                TextFont = _smallFont,
                BackgroundColor = panelBackground,
                ForegroundColor = foreground,
                SecondaryColor = secondary
            };

            // Canvas hierarchy
            _canvas.Children.Add(_headerPanel);
            _canvas.Children.Add(_contentPanel);
            _canvas.Children.Add(_statusBar);

            // After all widgets are created
            Program.WriteColor("InitializeWidgets: Widgets created", ConsoleColor.Yellow);

            ShowPage(_gamePagePanel);

            LayoutWidgets();

            // After LayoutWidgets
            Program.WriteColor("InitializeWidgets: Layout complete", ConsoleColor.Yellow);
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Activates the specified content page.
        /// </summary>
        /// <param name="page">The page to activate.</param>
        private void ShowPage(PanelWidget page)
        {
            ArgumentNullException.ThrowIfNull(page);

            _gamePagePanel.Visible = page == _gamePagePanel;
            _vrRuntimePagePanel.Visible = page == _vrRuntimePagePanel;
            _settingsPagePanel.Visible = page == _settingsPagePanel;
            _aboutPagePanel.Visible = page == _aboutPagePanel;

            _activePage = page;

            Color4 activeColor = new Color4(0.48f, 0.08f, 0.10f, 1.0f);
            Color4 inactiveColor = new Color4(0.105f, 0.105f, 0.12f, 1.0f);

            _gameLibraryButton.BackgroundColor =
                page == _gamePagePanel ? activeColor : inactiveColor;

            _vrRuntimeButton.BackgroundColor =
                page == _vrRuntimePagePanel ? activeColor : inactiveColor;

            _settingsButton.BackgroundColor =
                page == _settingsPagePanel ? activeColor : inactiveColor;

            _aboutButton.BackgroundColor =
                page == _aboutPagePanel ? activeColor : inactiveColor;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Positions and sizes the widgets according to the current client dimensions.
        /// </summary>
        private void LayoutWidgets()
        {
            float width = ClientSize.Width;
            float height = ClientSize.Height;

            const float headerHeight = 200.0f;
            const float statusHeight = 28.0f;
            const float outerPadding = 12.0f;
            const float panelSpacing = 12.0f;
            const float navigationWidth = 160.0f;
            const float detailsWidth = 320.0f;
            const float headerPadding = 12.0f;

            float contentY = headerHeight;
            float contentHeight = height - headerHeight - statusHeight;
            float navigationX = outerPadding;
            float navigationY = contentY + outerPadding;
            float navigationHeight = contentHeight - outerPadding * 2.0f;

            float pageX = navigationX + navigationWidth + panelSpacing;
            float pageY = navigationY;
            float pageWidth = width - pageX - outerPadding;
            float pageHeight = navigationHeight;

            // Header
            _headerPanel.X = 0.0f;
            _headerPanel.Y = 0.0f;
            _headerPanel.Width = width;
            _headerPanel.Height = headerHeight;

            const float emblemWidth = 540.0f;
            const float emblemHeight = 180.0f;
            const float textPadding = 24.0f;

            _emblemWidget.X = headerPadding;
            _emblemWidget.Y = 10.0f;
            _emblemWidget.Width = emblemWidth;
            _emblemWidget.Height = emblemHeight;
            _emblemWidget.PreserveAspect = false;

            float textX = headerPadding + emblemWidth + textPadding;
            float textWidth = width - textX - headerPadding;

            // Center the two text elements vertically as a group.
            _applicationTitle.X = textX;
            _applicationTitle.Y = 55.0f;
            _applicationTitle.Width = textWidth;
            _applicationTitle.Height = 36.0f;

            _applicationSubtitle.X = textX;
            _applicationSubtitle.Y = 99.0f;
            _applicationSubtitle.Width = textWidth;
            _applicationSubtitle.Height = 24.0f;

            // Content container
            _contentPanel.X = 0.0f;
            _contentPanel.Y = contentY;
            _contentPanel.Width = width;
            _contentPanel.Height = contentHeight;

            // Navigation
            _navigationPanel.X = navigationX;
            _navigationPanel.Y = navigationY;
            _navigationPanel.Width = navigationWidth;
            _navigationPanel.Height = navigationHeight;

            const float navigationPadding = 10.0f;
            const float navigationButtonHeight = 42.0f;
            const float navigationButtonSpacing = 8.0f;

            float navigationButtonX = navigationX + navigationPadding;
            float navigationButtonWidth = navigationWidth - navigationPadding * 2.0f;
            float navigationButtonY = navigationY + navigationPadding;

            _gameLibraryButton.X = navigationButtonX;
            _gameLibraryButton.Y = navigationButtonY;
            _gameLibraryButton.Width = navigationButtonWidth;
            _gameLibraryButton.Height = navigationButtonHeight;

            navigationButtonY += navigationButtonHeight + navigationButtonSpacing;

            _vrRuntimeButton.X = navigationButtonX;
            _vrRuntimeButton.Y = navigationButtonY;
            _vrRuntimeButton.Width = navigationButtonWidth;
            _vrRuntimeButton.Height = navigationButtonHeight;

            navigationButtonY += navigationButtonHeight + navigationButtonSpacing;

            _settingsButton.X = navigationButtonX;
            _settingsButton.Y = navigationButtonY;
            _settingsButton.Width = navigationButtonWidth;
            _settingsButton.Height = navigationButtonHeight;

            navigationButtonY += navigationButtonHeight + navigationButtonSpacing;

            _aboutButton.X = navigationButtonX;
            _aboutButton.Y = navigationButtonY;
            _aboutButton.Width = navigationButtonWidth;
            _aboutButton.Height = navigationButtonHeight;

            // Content pages
            _gamePagePanel.X = pageX;
            _gamePagePanel.Y = pageY;
            _gamePagePanel.Width = pageWidth;
            _gamePagePanel.Height = pageHeight;

            _vrRuntimePagePanel.X = pageX;
            _vrRuntimePagePanel.Y = pageY;
            _vrRuntimePagePanel.Width = pageWidth;
            _vrRuntimePagePanel.Height = pageHeight;

            _settingsPagePanel.X = pageX;
            _settingsPagePanel.Y = pageY;
            _settingsPagePanel.Width = pageWidth;
            _settingsPagePanel.Height = pageHeight;

            _aboutPagePanel.X = pageX;
            _aboutPagePanel.Y = pageY;
            _aboutPagePanel.Width = pageWidth;
            _aboutPagePanel.Height = pageHeight;

            // Game library
            float libraryWidth = pageWidth - detailsWidth - panelSpacing;

            _gameLibraryPanel.X = pageX;
            _gameLibraryPanel.Y = pageY;
            _gameLibraryPanel.Width = libraryWidth;
            _gameLibraryPanel.Height = pageHeight;

            _gameList.X = pageX;
            _gameList.Y = pageY;
            _gameList.Width = libraryWidth;
            _gameList.Height = pageHeight;

            // Game details
            float detailsX = pageX + libraryWidth + panelSpacing;

            _detailsPanel.X = detailsX;
            _detailsPanel.Y = pageY;
            _detailsPanel.Width = detailsWidth;
            _detailsPanel.Height = pageHeight;

            const float detailsPadding = 16.0f;
            float detailsInnerWidth = detailsWidth - detailsPadding * 2.0f;

            _detailsHeading.X = detailsX + detailsPadding;
            _detailsHeading.Y = pageY + detailsPadding;
            _detailsHeading.Width = detailsInnerWidth;
            _detailsHeading.Height = 24.0f;

            _gameTitle.X = detailsX + detailsPadding;
            _gameTitle.Y = pageY + 56.0f;
            _gameTitle.Width = detailsInnerWidth;
            _gameTitle.Height = 48.0f;

            _gameMetadata.X = detailsX + detailsPadding;
            _gameMetadata.Y = pageY + 112.0f;
            _gameMetadata.Width = detailsInnerWidth;
            _gameMetadata.Height = 80.0f;

            _launchButton.X = detailsX + detailsPadding;
            _launchButton.Y = pageY + pageHeight - 64.0f;
            _launchButton.Width = detailsInnerWidth;
            _launchButton.Height = 40.0f;

            // VR runtime page
            _vrRuntimeHeading.X = pageX + detailsPadding;
            _vrRuntimeHeading.Y = pageY + detailsPadding;
            _vrRuntimeHeading.Width = pageWidth - detailsPadding * 2.0f;
            _vrRuntimeHeading.Height = 32.0f;

            _vrRuntimeDescription.X = pageX + detailsPadding;
            _vrRuntimeDescription.Y = pageY + 64.0f;
            _vrRuntimeDescription.Width = pageWidth - detailsPadding * 2.0f;
            _vrRuntimeDescription.Height = 48.0f;

            // Settings page
            _settingsHeading.X = pageX + detailsPadding;
            _settingsHeading.Y = pageY + detailsPadding;
            _settingsHeading.Width = pageWidth - detailsPadding * 2.0f;
            _settingsHeading.Height = 32.0f;

            _settingsDescription.X = pageX + detailsPadding;
            _settingsDescription.Y = pageY + 64.0f;
            _settingsDescription.Width = pageWidth - detailsPadding * 2.0f;
            _settingsDescription.Height = 48.0f;

            // About page
            _aboutHeading.X = pageX + detailsPadding;
            _aboutHeading.Y = pageY + detailsPadding;
            _aboutHeading.Width = pageWidth - detailsPadding * 2.0f;
            _aboutHeading.Height = 32.0f;

            _aboutApplication.X = pageX + detailsPadding;
            _aboutApplication.Y = pageY + 64.0f;
            _aboutApplication.Width = pageWidth - detailsPadding * 2.0f;
            _aboutApplication.Height = 40.0f;

            _aboutDescription.X = pageX + detailsPadding;
            _aboutDescription.Y = pageY + 108.0f;
            _aboutDescription.Width = pageWidth - detailsPadding * 2.0f;
            _aboutDescription.Height = 28.0f;

            _aboutCopyright.X = pageX + detailsPadding;
            _aboutCopyright.Y = pageY + 148.0f;
            _aboutCopyright.Width = pageWidth - detailsPadding * 2.0f;
            _aboutCopyright.Height = 24.0f;

            _aboutFramework.X = pageX + detailsPadding;
            _aboutFramework.Y = pageY + 208.0f;
            _aboutFramework.Width = pageWidth - detailsPadding * 2.0f;
            _aboutFramework.Height = 28.0f;

            _aboutFrameworkLink.X = pageX + detailsPadding;
            _aboutFrameworkLink.Y = pageY + 244.0f;
            _aboutFrameworkLink.Width = 260.0f;
            _aboutFrameworkLink.Height = 36.0f;

            // Status bar
            _statusBar.X = 0.0f;
            _statusBar.Y = height - statusHeight;
            _statusBar.Width = width;
            _statusBar.Height = statusHeight;
        }

        //--------------------------------------------------------------------------------------------------
        /// <summary>
        ///     Releases the resources owned by the main form's widgets.
        /// </summary>
        private void DisposeWidgets()
        {
            _applicationEmblem?.Dispose();

            _titleFont?.Dispose();
            _headingFont?.Dispose();
            _bodyFont?.Dispose();
            _smallFont?.Dispose();
        }
    }
}
