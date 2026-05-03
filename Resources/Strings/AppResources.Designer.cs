#nullable enable
using System.Globalization;
using System.Resources;

namespace GloveBox.Resources.Strings
{
    internal static class AppResources
    {
        private static ResourceManager? _resourceManager;

        internal static ResourceManager ResourceManager
        {
            get
            {
                _resourceManager ??= new ResourceManager(
                    "GloveBox.Resources.Strings.AppResources",
                    typeof(AppResources).Assembly);
                return _resourceManager;
            }
        }

        internal static CultureInfo? Culture { get; set; }

        internal static string GetString(string key)
        {
            return ResourceManager.GetString(key, Culture) ?? key;
        }
    }
}
