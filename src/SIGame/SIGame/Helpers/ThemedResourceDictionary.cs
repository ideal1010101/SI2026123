using System;
using System.Windows;

namespace SIGame.Helpers;

/// <summary>
/// Resource dictionary which loads one of two dictionaries depending on <see cref="ThemeManager.IsDarkTheme" />.
/// </summary>
/// <remarks>
/// Both sources are declared in XAML, but only the one matching the active theme is loaded.
/// The order in which the properties are set does not matter.
/// </remarks>
public sealed class ThemedResourceDictionary : ResourceDictionary
{
    private Uri? _defaultSource;
    private Uri? _darkSource;

    /// <summary>
    /// Gets or sets the dictionary loaded for the default theme.
    /// </summary>
    public Uri? DefaultSource
    {
        get => _defaultSource;
        set
        {
            _defaultSource = value;
            UpdateSource();
        }
    }

    /// <summary>
    /// Gets or sets the dictionary loaded for the dark theme.
    /// </summary>
    public Uri? DarkSource
    {
        get => _darkSource;
        set
        {
            _darkSource = value;
            UpdateSource();
        }
    }

    private void UpdateSource()
    {
        var source = ThemeManager.IsDarkTheme ? _darkSource : _defaultSource;

        if (source != null && Source != source)
        {
            Source = source;
        }
    }
}
