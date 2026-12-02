namespace SIGame.Helpers;

/// <summary>
/// Provides application color theme selection.
/// </summary>
/// <remarks>
/// The theme is applied while application resources are loaded (see <see cref="ThemedResourceDictionary" />),
/// so <see cref="IsDarkTheme" /> must be set before <c>App.InitializeComponent</c> is called.
/// Changing the setting afterwards takes effect on the next app start.
/// </remarks>
public static class ThemeManager
{
    private const string DefaultMainBackground = "/SIGame;component/Theme/main_background.png";
    private const string DarkMainBackground = "/SIGame;component/Theme/main_background_dark.png";

    private const string DefaultStudiaBackground = "/SIGame;component/Theme/studia.png";
    private const string DarkStudiaBackground = "/SIGame;component/Theme/studia_dark.png";

    /// <summary>
    /// Is dark theme active for the current app run.
    /// </summary>
    public static bool IsDarkTheme { get; set; }

    /// <summary>
    /// Gets relative resource path of the default main menu background image for the active theme.
    /// </summary>
    public static string MainBackgroundPath => IsDarkTheme ? DarkMainBackground : DefaultMainBackground;

    /// <summary>
    /// Gets relative resource path of the default game studio background image for the active theme.
    /// </summary>
    public static string StudiaBackgroundPath => IsDarkTheme ? DarkStudiaBackground : DefaultStudiaBackground;
}
