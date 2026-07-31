# Queuing Theory Suite

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
![UI](https://img.shields.io/badge/UI-WPF%20%7C%20MVVM-333333)
![Status](https://img.shields.io/badge/status-active-2FCB84)

A Windows desktop application (.NET 8 / WPF) for exploring single-server
queueing models — **M/M/1**, **M/G/1**, and **G/G/1**. It combines
closed-form analytical calculators, a discrete-event simulation engine, and
interactive charts in a single, modern interface, so theoretical predictions
can be computed, visualized, and validated against simulated behaviour
without leaving the app.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
  - [Requirements](#requirements)
  - [Build & Run](#build--run)
- [Application Tour](#application-tour)
- [The Models](#the-models)
- [Validating the Math](#validating-the-math)
- [PDF Reports](#pdf-reports)
- [Extending the Project](#extending-the-project)
- [License](#license)

---

## Overview

Queueing theory underpins the performance of most service and infrastructure
systems — checkout lines, call centres, web servers, hospital triage desks,
production stations. Sizing them correctly usually means working through
closed-form formulas by hand or trusting a black-box spreadsheet. This
project replaces that with a single tool that:

1. Computes exact or approximate queueing metrics instantly from your inputs.
2. Cross-checks those results against a real discrete-event simulation.
3. Visualizes sensitivity and model comparisons with live charts.
4. Exports everything as a polished, shareable PDF report.

## Features

- **Three queueing models** — M/M/1 (exact), M/G/1 (Pollaczek–Khinchine),
  and G/G/1 (Kingman / Allen–Cunneen approximation).
- **Instant analytical results** — L, Lq, W, Wq, ρ, and P0, recalculated live
  as inputs change, alongside a live Lq-vs-ρ sensitivity chart.
- **Discrete-event simulation engine** — built on Lindley's recursion, with
  Exponential, Deterministic, Uniform, Normal, and Gamma arrival/service
  distributions, plus a convergence chart.
- **Model comparison view** — overlays Lq across all three models as ρ
  increases, to visualize how arrival/service variability (Ca², Cs²) affects
  queue length.
- **One-click PDF reports** — inputs, governing formula, results table,
  sensitivity chart, and an auto-generated plain-English interpretation.
- **Configurable settings** — decimal precision, a custom time-unit label,
  a default export folder, and a choice of animated backgrounds.

## Tech Stack

| Layer            | Technology                                                   |
|-------------------|---------------------------------------------------------------|
| Language & runtime | C#, .NET 8                                                    |
| UI framework       | WPF, MVVM architecture                                        |
| Charting           | [OxyPlot.Wpf](https://oxyplot.github.io/)                     |
| PDF generation     | [QuestPDF](https://www.questpdf.com/)                         |
| Build tooling      | `dotnet` CLI / Visual Studio Code with the C# Dev Kit         |

## Project Structure

```
QueuingSuite.sln
QueuingSuite.Core/                 Plain C# library — no UI dependencies
├─ Models/                         DistributionType, QueueInput, QueueMetrics, SimulationResult
├─ Analytical/                     MM1Calculator, MG1Calculator, GG1Calculator
├─ Simulation/                     Customer, RandomVariateGenerator, QueueSimulationEngine
└─ Reporting/                      ReportData, ReportNarrative, ReportGenerator (QuestPDF)

QueuingSuite.App/                  WPF front end (MVVM), Windows only
├─ Themes/Theme.xaml               Colors, typography, control styles
├─ Converters/                     StringEqualsConverter, StringToVisibilityConverter
├─ ViewModels/                     MainViewModel, HomeViewModel, CalculatorViewModel,
│                                  SimulationViewModel, ComparisonViewModel, RelayCommand, …
├─ Views/                          HomeView, CalculatorView, SimulationView, ComparisonView, …
└─ MainWindow.xaml                 Sidebar navigation shell
```

`QueuingSuite.Core` has no WPF dependency, so it is independently unit-testable,
reusable from another front end, and cross-platform on its own — only
`QueuingSuite.App` is Windows-only.

## Getting Started

### Requirements

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio Code with the **C# Dev Kit** extension (or the plain C#
  extension plus the `dotnet` CLI)

### Build & Run

```bash
# 1. Open the QueuingSuite folder, then restore and build the solution
dotnet restore
dotnet build

# 2. Run the app
dotnet run --project QueuingSuite.App
```

This pulls two dependencies from nuget.org: **OxyPlot.Wpf** (charts) and
**QuestPDF** (PDF reports, referenced by `QueuingSuite.Core`). If the pinned
`OxyPlot.Wpf` version in `QueuingSuite.App.csproj` (`2.1.2`) fails to
resolve on a machine that hasn't restored it before, run:

```bash
cd QueuingSuite.App
dotnet add package OxyPlot.Wpf
```

which rewrites the reference to the latest available version.

Alternatively, use VS Code's built-in **Run and Debug** (F5) after generating
launch assets via **Command Palette → ".NET: Generate Assets for Build and
Debug"**.

## Application Tour

| Tab            | What it does |
|-----------------|--------------|
| **Home**        | Landing page and quick model overview. |
| **Calculator**  | Pick a model, enter λ/μ (and variances where relevant), and get L, Lq, W, Wq, ρ, P0 instantly, with a live sensitivity chart. Includes **Export PDF Report**. |
| **Simulation**  | Configure arrival/service distributions and run a real discrete-event simulation; results appear next to the G/G/1 analytical approximation for comparison, with a convergence chart. |
| **Comparison**  | Overlays Lq for all three models as ρ increases. |
| **Settings**    | Decimal precision, time-unit label, animated background, and default PDF export folder — persisted to `%AppData%\QueuingSuite\settings.json`. |
| **About**       | Model assumptions, formulas, and a metric glossary — the same narrative text used in PDF reports. |

## The Models

| Model  | Solution type | Notes |
|--------|----------------|-------|
| M/M/1  | Exact, closed-form | Poisson arrivals, exponential service. |
| M/G/1  | Exact, closed-form | Pollaczek–Khinchine formula; general service-time distribution. |
| G/G/1  | Approximation | No exact closed-form solution exists in general. |

G/G/1 is handled with **Kingman's approximation**:

```
Wq ≈ ((Ca² + Cs²) / 2) · (ρ / (1 - ρ)) · E[S]
```

This is asymptotically exact as ρ → 1 but can noticeably over- or
under-estimate away from heavy traffic, especially for low-variance
distributions. The **Simulation** tab exists specifically to check the
approximation against a real simulated run for your exact parameters.

## Validating the Math

Before the UI was built, the Core formulas were cross-checked against the
simulation engine over 200,000 simulated customers per run:

| Model                         | Metric | Analytical | Simulated |
|--------------------------------|:------:|-----------:|----------:|
| M/M/1 (λ=4, μ=5)                | Lq     | 3.2000     | 3.2274    |
| M/D/1 (λ=4, μ=5)                | Lq     | 1.6000     | 1.6144    |
| G/G/1 (uniform, λ=4, μ=5)       | Lq     | 0.2880     | 0.1969    |

The G/G/1 gap is expected — it's the approximation error inherent to
Kingman's formula for low-variance distributions like Uniform, not a bug.

## PDF Reports

The **Calculator** tab's **Export PDF Report** button writes a multi-section
report to a file you choose: inputs, the governing formula for the selected
model, the results table, the current sensitivity chart (rendered via
OxyPlot's `PngExporter` and embedded as an image), and an auto-generated
plain-English interpretation (utilization commentary, model-specific
caveats such as Kingman's approximation error, etc.).

The report layout lives entirely in
`QueuingSuite.Core.Reporting.ReportGenerator` and has no WPF dependency, so
it's straightforward to reuse from the Simulation and Comparison tabs, or
to unit test independently of the UI.

## Extending the Project

- **Add a multi-server model (M/M/c)** — add a new calculator in
  `Analytical/` and a new entry in the Calculator tab's model list.
- **Wire up more report exports** — reuse `ReportGenerator` from
  `SimulationViewModel` (pass a `SimulationResult`) and
  `ComparisonViewModel` (pass all three `QueueMetrics`).
- **Batch simulation runs** — add a mode to the Simulation tab that shows
  confidence intervals instead of a single run's point estimate.

