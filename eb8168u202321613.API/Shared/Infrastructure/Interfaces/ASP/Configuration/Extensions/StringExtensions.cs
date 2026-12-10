using Humanizer;

namespace UrbanFood.API.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>
/// Provides string transformations for REST route naming.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class StringExtensions
{
    /// <summary>
    /// Converts a string to kebab case.
    /// </summary>
    /// <param name="text">The original string.</param>
    /// <returns>The converted string.</returns>
    public static string ToKebabCase(this string text)
    {
        return text.Underscore().Replace('_', '-');
    }
}