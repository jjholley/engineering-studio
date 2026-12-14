# Engineering Studio

A Windows desktop app for reviewing electromechanical designs across Onshape and Flux, laid out like Altium:
a Projects panel on the left and tabs on the right.

- **Home tab**: shows whether you are signed in to Onshape and Flux, and an overview of the selected project
  (its Onshape documents, Flux boards and recently changed files).
- **Projects panel**: every file in `projects/`. Click a document to open it in a tab.
- **Tabs**: drag a tab out of the strip to give it its own window (for another monitor), and drag it back to merge.
  Sign-ins are shared by every tab and window.

## Build and run

Needs the .NET 8 SDK on Windows 10 or 11.

```
dotnet run --project src/EngineeringStudio
```

## Projects

Each `projects/*.json` file lists a project's Onshape documents and Flux projects:

```json
{
  "name": "My project",
  "description": "One line about it",
  "onshape": [ { "name": "Main assembly", "url": "https://cad.onshape.com/documents/..." } ],
  "flux": [ { "name": "Main board", "url": "https://www.flux.ai/..." } ],
  "exportFolder": "C:/path/to/exports"
}
```

## Layout

- `src/EngineeringStudio` - the app
- `projects` - one JSON file per design project
- `featurescript` - review features and custom tables to paste into Onshape Feature Studios
