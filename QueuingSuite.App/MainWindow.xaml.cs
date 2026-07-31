using System.ComponentModel;
using System.Windows;
using QueuingSuite.App.Services;

namespace QueuingSuite.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        ApplyBackgroundAnimationSetting();
        SettingsService.Instance.PropertyChanged += OnSettingsChanged;
        Unloaded += (_, _) => SettingsService.Instance.PropertyChanged -= OnSettingsChanged;
    }

    private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SettingsService.BackgroundStyle))
        {
            ApplyBackgroundAnimationSetting();
        }
    }

    private void ApplyBackgroundAnimationSetting()
    {
        // Exactly one background layer is ever visible — selecting "3D network"
        // does not also render bubbles, and vice versa.
        var style = SettingsService.Instance.BackgroundStyle;

        Bubbles.Visibility = style == "Bubbles" ? Visibility.Visible : Visibility.Collapsed;
        NetworkScene.Visibility = style == "Network3D" ? Visibility.Visible : Visibility.Collapsed;
    }
}
