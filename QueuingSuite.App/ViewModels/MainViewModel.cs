namespace QueuingSuite.App.ViewModels;

public class MainViewModel : ViewModelBase
{
    public HomeViewModel HomeVM { get; } = new();
    public CalculatorViewModel CalculatorVM { get; } = new();
    public SimulationViewModel SimulationVM { get; } = new();
    public ComparisonViewModel ComparisonVM { get; } = new();
    public SettingsViewModel SettingsVM { get; } = new();
    public AboutViewModel AboutVM { get; } = new();

    private string _currentTab = "Home";
    public string CurrentTab
    {
        get => _currentTab;
        set
        {
            if (SetProperty(ref _currentTab, value))
                OnPropertyChanged(nameof(CurrentViewModel));
        }
    }

    public object CurrentViewModel => CurrentTab switch
    {
        "Calculator" => CalculatorVM,
        "Simulation" => SimulationVM,
        "Comparison" => ComparisonVM,
        "Settings" => SettingsVM,
        "About" => AboutVM,
        _ => HomeVM
    };
}
