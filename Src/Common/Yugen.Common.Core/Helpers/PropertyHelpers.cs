using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace Yugen.Common.Core.Helpers;

public static class PropertyHelpers
{
    private static PropertyInfo? PropertyInfo<T>(string name)
    {
        return typeof(T).GetProperty(name);
    }

    private static DisplayAttribute? GetDisplayAttribute<T>(string name)
    {
        return PropertyInfo<T>(name)?
            .GetCustomAttributes(typeof(DisplayAttribute), true)
            .Cast<DisplayAttribute>()
            .SingleOrDefault();
    }

    public static string? GetPropertyDisplayName<T>(string name)
    {
        var attribute = GetDisplayAttribute<T>(name);
        return attribute?.Name;
    }

    public static string? GetPropertyDisplayDescription<T>(string name)
    {
        var attribute = GetDisplayAttribute<T>(name);
        return attribute?.Description;
    }
}