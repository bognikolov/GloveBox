using System.Globalization;

namespace GloveBox.Converters
{
    public class LocalizedDateConverter : IValueConverter
    {
        public static string CurrentLanguage { get; set; } = "English";

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not DateTime dt) return string.Empty;
            var lang = parameter as string ?? CurrentLanguage;
            var ci = lang == "Bulgarian"
                ? new CultureInfo("bg-BG")
                : CultureInfo.InvariantCulture;
            return dt.ToString("dd MMM yyyy", ci);
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => DateTime.Now;
    }
}
