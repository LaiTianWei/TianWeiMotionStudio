using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Input;

namespace Nodify.Shared;

public static class ThemeManager
{
    private static readonly string? assemblyName = Assembly.GetEntryAssembly()?.GetName().Name;

    private static readonly Dictionary<string, List<Uri>> themesUris = [];
    private static readonly Dictionary<string, List<ResourceDictionary>> themesResources = [];

    public static string? ActiveTheme { get; private set; }

    private static readonly List<string> availableThemes = [];
    public static IReadOnlyCollection<string> AvailableThemes => availableThemes;


    static ThemeManager()
    {
        PreloadTheme("Dark");
        PreloadTheme("Light");
        PreloadTheme("Nodify");
    }

    private static List<ResourceDictionary> FindExistingResources(List<Uri> uris)
    {
        var result = new List<ResourceDictionary>();
        foreach (var d in Application.Current.Resources.MergedDictionaries)
        {
            if (d.Source != null && uris.Contains(d.Source))
            {
                result.Add(d);
            }
        }

        return result;
    }

    private static void PreloadTheme(string themeName)
    {
        if (!themesUris.TryGetValue(themeName, out var preload))
        {
            preload = new List<Uri>(3)
            {
                new($"pack://application:,,,/Nodify;component/Themes/{themeName}.xaml"),
                new($"pack://application:,,,/Nodify.Shared;component/Themes/{themeName}.xaml")
            };

            if (assemblyName != null)
            {
                preload.Add(new Uri($"pack://application:,,,/{assemblyName};component/Themes/{themeName}.xaml"));
            }

            themesUris.Add(themeName, preload);
        }

        var resources = FindExistingResources(preload);
        if (resources.Count == 0)
        {
            for (int i = 0; i < preload.Count; i++)
            {
                try
                {
                    resources.Add(new ResourceDictionary
                    {
                        Source = preload[i]
                    });
                }
                catch
                {

                }
            }
        }
        else ActiveTheme ??= themeName;

        themesResources.Add(themeName, resources);
        availableThemes.Add(themeName);
    }

    public static void SetNextTheme()
    {
        if (ActiveTheme != null)
        {
            var i = availableThemes.IndexOf(ActiveTheme);
            var next = i + 1 == availableThemes.Count ? 0 : i + 1;

            SetTheme(availableThemes[next]);
        }
        else if (availableThemes.Count > 0)
        {
            SetTheme(availableThemes[0]);
        }
    }

    public static void SetTheme(string themeName)
    {
        if (!themesResources.ContainsKey(themeName))
        {
            PreloadTheme(themeName);
        }

        // Load new theme if it is valid
        if (themesResources.TryGetValue(themeName, out var resources))
        {
            foreach (var res in resources)
            {
                Application.Current.Resources.MergedDictionaries.Insert(0, res);
            }

            // Unload current theme
            if (ActiveTheme != null)
            {
                foreach (var res in themesResources[ActiveTheme])
                {
                    Application.Current.Resources.MergedDictionaries.Remove(res);
                }
            }

            ActiveTheme = themeName;
        }
    }
}
