using System.Globalization;
using Esri.ArcGISRuntime.UtilityNetworks;

namespace Esri.ArcGISRuntime.Toolkit.Internal;

internal sealed partial class UtilityTraceFunctionTypeConverter : IValueConverter
{
    object? IValueConverter.Convert(object? value, Type targetType, object? parameter,
#if WINDOWS_XAML
        string language)
#else
        CultureInfo culture)
#endif
        => value switch
        {
            UtilityTraceFunctionType.Add => Properties.Resources.GetString("UtilityNetworkTraceToolFunctionAdd"),
            UtilityTraceFunctionType.Average => Properties.Resources.GetString("UtilityNetworkTraceToolFunctionAverage"),
            UtilityTraceFunctionType.Count => Properties.Resources.GetString("UtilityNetworkTraceToolFunctionCount"),
            UtilityTraceFunctionType.Max => Properties.Resources.GetString("UtilityNetworkTraceToolFunctionMax"),
            UtilityTraceFunctionType.Min => Properties.Resources.GetString("UtilityNetworkTraceToolFunctionMin"),
            UtilityTraceFunctionType.Subtract => Properties.Resources.GetString("UtilityNetworkTraceToolFunctionSubtract"),
            _ => value?.ToString(),
        };

    object IValueConverter.ConvertBack(object? value, Type targetType, object? parameter,
#if WINDOWS_XAML
        string language)
#else
        CultureInfo culture)
#endif
        => throw new NotSupportedException();
}
