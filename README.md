# Engineering Studio

A Windows desktop app for reviewing electromechanical designs across Onshape and Flux on several monitors.
It opens three windows: Onshape, Flux and a review page. Each window reopens where you last left it.

## Build and run

Needs the .NET 8 SDK (or Visual Studio 2022 with the WinUI workload) on Windows 10 or 11.

```
dotnet run --project src/EngineeringStudio
```

To open a different project file: `dotnet run --project src/EngineeringStudio -- projects/other.json`

## First run

1. Put the launcher's Onshape document link and Flux project link in `projects/cosmos-launcher.json`.
2. Sign in to Onshape and Flux in their windows. Sign-ins are kept in `%LOCALAPPDATA%\EngineeringStudio\WebView2`.
3. Drag each window to the monitor you want. The layout is saved when a window closes.

## Layout

- `src/EngineeringStudio` - the app
- `projects` - one JSON file per design project
- `featurescript` - review features and custom tables to paste into Onshape Feature Studios
- `exports` - Onshape and Flux exports (ignored by git)
