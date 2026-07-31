# Queuing Theory Suite

A Windows desktop app (.NET 8 / WPF) for exploring single-server queueing
models: **M/M/1**, **M/G/1**, and **G/G/1**. It combines closed-form
analytical calculators, a discrete-event simulation engine, and interactive
charts, all wrapped in a modern UI.

## What's inside

- **QueuingSuite.Core** — plain C# class library, no UI dependencies.
  - `Analytical/` — `MM1Calculator`, `MG1Calculator` (Pollaczek-Khinchine
    formula), `GG1Calculator` (Kingman / Allen-Cunneen approximation).
  - `Simulation/` — `QueueSimulationEngine`, a discrete-event simulator built
    on Lindley's recursion, plus `RandomVariateGenerator` supporting
    Exponential, Deterministic, Uniform, Normal and Gamma distributions.
  - `Models/` — shared input/output types (`QueueInput`, `QueueMetrics`,
    `SimulationResult`).
- **QueuingSuite.App** — WPF app (MVVM), Windows only.
  - `Views/Home` — landing page.
  - `Views/Calculator` — pick a model, enter λ/μ (and variances where
    relevant), get L, Lq, W, Wq, ρ, P0 instantly, plus a live Lq-vs-ρ
    sensitivity chart. **Export PDF Report** produces a professional report
    (inputs, the model's formula, results table, the sensitivity chart, and an
    auto-generated plain-English interpretation) via `QueuingSuite.Core.Reporting`.
  - `Views/Simulation` — configure arrival/service distributions and run a
    real discrete-event simulation; results are shown next to the G/G/1
    analytical approximation for comparison, with a convergence chart.
  - `Views/Comparison` — overlays Lq for all three models as ρ increases, so
    you can see how variability (Ca², Cs²) affects queue length.
  - `Views/Settings` — decimal precision, a time-unit label shown next to
    W/Wq, a toggle for the animated background, and a default folder for
    PDF exports. Persisted to `%AppData%\QueuingSuite\settings.json` via
    `Services/SettingsService`.
  - `Views/About` — model assumptions and formulas (pulled from
    `QueuingSuite.Core.Reporting.ReportNarrative`, the same text used in PDF
    reports) plus a metric glossary.

## Requirements

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- VS Code with the **C# Dev Kit** extension (or plain C# extension + the
  `dotnet` CLI)

WPF is a Windows-only UI framework, so `QueuingSuite.App` will only build and
run on Windows. `QueuingSuite.Core` is plain .NET and is cross-platform.

## Building & running in VS Code

1. Open the `QueuingSuite` folder in VS Code.
2. Open a terminal and restore + build the whole solution:
   ```
   dotnet restore
   dotnet build
   ```
   This will pull down the external dependencies from nuget.org: **OxyPlot.Wpf**
   (charts) and **QuestPDF** (PDF report generation, referenced by
   `QueuingSuite.Core`). If your machine has never restored an OxyPlot.Wpf
   package before and the pinned version in `QueuingSuite.App.csproj`
   (`2.1.2`) isn't resolvable for some reason, just run:
   ```
   cd QueuingSuite.App
   dotnet add package OxyPlot.Wpf
   ```
   which will rewrite the reference to whatever the latest available version
   is.
3. Run the app:
   ```
   dotnet run --project QueuingSuite.App
   ```
   Or use VS Code's built-in "Run and Debug" (F5) once you've generated
   launch assets (Command Palette → ".NET: Generate Assets for Build and
   Debug").

## A note on the G/G/1 model

Unlike M/M/1 and M/G/1, G/G/1 has **no exact closed-form solution** in
general. This app uses **Kingman's approximation**:

```
Wq ≈ ((Ca² + Cs²) / 2) · (ρ / (1 - ρ)) · E[S]
```

which is asymptotically exact as ρ → 1 but can noticeably over- or
under-estimate away from heavy traffic, especially for low-variance
distributions. The Simulation tab is there specifically so you can check the
approximation against a real simulated run for your exact parameters.

## Validating the math

Before wiring up the UI, the Core formulas were cross-checked against the
simulation engine (200,000 simulated customers each):

| Model              | Metric | Analytical | Simulated |
|---------------------|--------|-----------:|----------:|
| M/M/1 (λ=4, μ=5)     | Lq     | 3.2000     | 3.2274    |
| M/D/1 (λ=4, μ=5)     | Lq     | 1.6000     | 1.6144    |
| G/G/1 (uniform, λ=4, μ=5) | Lq | 0.2880 | 0.1969    |

The G/G/1 gap above is expected — it's the approximation error inherent to
Kingman's formula for low-variance distributions like Uniform, not a bug.

## Project structure

```
QueuingSuite.sln
QueuingSuite.Core/
  Models/            DistributionType, QueueInput, QueueMetrics, SimulationResult
  Analytical/         MM1Calculator, MG1Calculator, GG1Calculator
  Simulation/         Customer, RandomVariateGenerator, QueueSimulationEngine
  Reporting/          ReportData, ReportNarrative, ReportGenerator (QuestPDF)
QueuingSuite.App/
  Themes/Theme.xaml   Colors, typography, control styles
  Converters/         StringEqualsConverter (tab navigation),
                      StringToVisibilityConverter (status messages)
  ViewModels/         MainViewModel, HomeViewModel, CalculatorViewModel,
                      SimulationViewModel, ComparisonViewModel,
                      RelayCommand, NotifyingRelayCommand, ViewModelBase
  Views/              HomeView, CalculatorView, SimulationView, ComparisonView
  MainWindow.xaml     Sidebar navigation shell
```

## PDF reports

The Calculator tab has an **Export PDF Report** button that writes a
multi-section report to a file you pick: inputs, the governing formula for
the selected model, the results table, the current sensitivity chart
(rendered via OxyPlot's `PngExporter` and embedded as an image), and an
auto-generated plain-English interpretation (utilization commentary,
model-specific caveats such as Kingman's approximation error, etc.). The
report layout lives entirely in `QueuingSuite.Core.Reporting.ReportGenerator`
and has no WPF dependency, so it's straightforward to reuse from the
Simulation and Comparison tabs (pass a `SimulationResult` and/or multiple
`QueueMetrics` into `ReportData`) or to unit test independently of the UI.

## Extending it

- Add a multi-server model (M/M/c) by adding a new calculator in
  `Analytical/` and a new entry in the Calculator tab's model list.
- Wire the same `ReportGenerator` into `SimulationViewModel` (pass a
  `SimulationResult`) and `ComparisonViewModel` (pass all three
  `QueueMetrics`) for report export from those tabs too.
- Add a "batch of runs" mode to the Simulation tab to show confidence
  intervals instead of a single run's point estimate.
