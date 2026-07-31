using OxyPlot;

namespace QueuingSuite.App.Theming;

/// <summary>
/// OxyPlot color constants mirroring the palette in <c>Themes/Theme.xaml</c>.
/// XAML resources aren't reachable from chart-construction code (OxyPlot
/// models are built in C#, not styled via WPF resources), so this keeps the
/// three charts (Calculator, Simulation, Comparison) visually consistent
/// with the rest of the dark theme without repeating hex values everywhere.
/// </summary>
public static class ChartTheme
{
    public static readonly OxyColor PlotAreaBorder = OxyColor.FromRgb(0x26, 0x2E, 0x45);
    public static readonly OxyColor AxisText = OxyColor.FromRgb(0xC7, 0xCC, 0xDA);
    public static readonly OxyColor GridlineColor = OxyColor.FromRgb(0x1E, 0x24, 0x36);

    public static readonly OxyColor Accent = OxyColor.FromRgb(0x5B, 0x7C, 0xFA);
    public static readonly OxyColor Success = OxyColor.FromRgb(0x2F, 0xCB, 0x84);
    public static readonly OxyColor Warning = OxyColor.FromRgb(0xF5, 0xA6, 0x23);
    public static readonly OxyColor Danger = OxyColor.FromRgb(0xFF, 0x62, 0x59);

    /// <summary>Applies the shared border/text/background styling to a plot model.</summary>
    public static void Apply(PlotModel model)
    {
        model.PlotAreaBorderColor = PlotAreaBorder;
        model.TextColor = AxisText;
        model.Background = OxyColors.Transparent;
    }
}
