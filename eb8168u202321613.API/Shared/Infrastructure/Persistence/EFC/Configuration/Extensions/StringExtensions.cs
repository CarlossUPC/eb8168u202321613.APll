using Humanizer;

namespace UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// Provides string transformations for database naming.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class StringExtensions
{
    /// <summary>
    /// Converts a string to snake case.
    /// </summary>
    /// <param name="text">The original string.</param>
    /// <returns>The converted string.</returns>
    public static string ToSnakeCase(this string text)
    {
        return text.Underscore();
    }

    /// <summary>
    /// Converts a string to its plural form.
    /// </summary>
    /// <param name="text">The original string.</param>
    /// <returns>The pluralized string.</returns>
    public static string ToPlural(this string text)
    {
        return text.Pluralize(false);
    }
}