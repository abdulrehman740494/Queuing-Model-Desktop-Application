using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using QueuingSuite.Core.Analytical;
using QueuingSuite.Core.Models;

namespace QueuingSuite.App.ViewModels;

/// <summary>
/// Sweeps traffic intensity ρ (by varying λ against a fixed μ) and plots Lq
/// for all three models side by side, so the effect of service/arrival
/// variability on queue length is directly visible.
/// </summary>
public class ComparisonViewModel : ViewModelBase
{
    private double _serviceRate = 5;
    public double ServiceRate { get => _serviceRate; set { if (SetProperty(ref _serviceRate, value)) Recalculate(); } }

    private double _serviceScv = 1.0;
    public double ServiceScv { get => _serviceScv; set { if (SetProperty(ref _serviceScv, value)) Recalculate(); } }

    private double _arrivalScv = 1.5;
    public double ArrivalScv { get => _arrivalScv; set { if (SetProperty(ref _arrivalScv, value)) Recalculate(); } }

    public PlotModel ComparisonPlot { get; } = new();

    public ComparisonViewModel()
    {
        BuildPlotSkeleton();
        Recalculate();
    }

    private void BuildPlotSkeleton()
    {
        ComparisonPlot.Title = "Expected Queue Length (Lq) vs. Traffic Intensity (ρ)";
        Theming.ChartTheme.Apply(ComparisonPlot);

        ComparisonPlot.Legends.Add(new Legend
        {
            LegendPosition = LegendPosition.TopLeft,
            LegendPlacement = LegendPlacement.Inside,
            LegendTextColor = Theming.ChartTheme.AxisText
        });

        ComparisonPlot.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Bottom,
            Title = "ρ (utilization)",
            Minimum = 0,
            Maximum = 1,
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = Theming.ChartTheme.GridlineColor
        });
        ComparisonPlot.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Left,
            Title = "Lq (expected customers waiting)",
            Minimum = 0,
            MajorGridlineStyle = LineStyle.Solid,
            MajorGridlineColor = Theming.ChartTheme.GridlineColor
        });

        ComparisonPlot.Series.Add(new LineSeries { Title = "M/M/1", Color = Theming.ChartTheme.Accent, StrokeThickness = 3 });
        ComparisonPlot.Series.Add(new LineSeries { Title = "M/G/1", Color = Theming.ChartTheme.Success, StrokeThickness = 3 });
        ComparisonPlot.Series.Add(new LineSeries { Title = "G/G/1 (approx.)", Color = Theming.ChartTheme.Warning, StrokeThickness = 3, LineStyle = LineStyle.Dash });
    }

    private void Recalculate()
    {
        var mm1 = (LineSeries)ComparisonPlot.Series[0];
        var mg1 = (LineSeries)ComparisonPlot.Series[1];
        var gg1 = (LineSeries)ComparisonPlot.Series[2];
        mm1.Points.Clear();
        mg1.Points.Clear();
        gg1.Points.Clear();

        double meanService = 1.0 / ServiceRate;
        double serviceVariance = ServiceScv * meanService * meanService;

        for (double rho = 0.05; rho <= 0.95; rho += 0.02)
        {
            double lambda = rho * ServiceRate;
            double meanInterarrival = 1.0 / lambda;

            // M/M/1: Poisson arrivals (Ca^2 = 1), exponential service (Cs^2 = 1) — always.
            var mm1Input = new QueueInput
            {
                ArrivalRate = lambda,
                ServiceRate = ServiceRate,
                ServiceTimeVariance = meanService * meanService,
                ArrivalTimeVariance = meanInterarrival * meanInterarrival
            };
            if (mm1Input.Validate() is null)
                mm1.Points.Add(new DataPoint(rho, MM1Calculator.Calculate(mm1Input).Lq));

            // M/G/1: Poisson arrivals (Ca^2 = 1), general service using the chosen Cs^2.
            var mg1Input = new QueueInput
            {
                ArrivalRate = lambda,
                ServiceRate = ServiceRate,
                ServiceTimeVariance = serviceVariance,
                ArrivalTimeVariance = meanInterarrival * meanInterarrival
            };
            if (mg1Input.Validate() is null)
                mg1.Points.Add(new DataPoint(rho, MG1Calculator.Calculate(mg1Input).Lq));

            // G/G/1: general arrivals and service using the chosen Ca^2 and Cs^2.
            var gg1Input = new QueueInput
            {
                ArrivalRate = lambda,
                ServiceRate = ServiceRate,
                ServiceTimeVariance = serviceVariance,
                ArrivalTimeVariance = ArrivalScv * meanInterarrival * meanInterarrival
            };
            if (gg1Input.Validate() is null)
                gg1.Points.Add(new DataPoint(rho, GG1Calculator.Calculate(gg1Input).Lq));
        }

        ComparisonPlot.InvalidatePlot(true);
    }
}
