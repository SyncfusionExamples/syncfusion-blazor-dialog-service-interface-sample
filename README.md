# syncfusion-blazor-dialog-service-interface-sample

A **Blazor Web App** that shows how to use the **Syncfusion Blazor Dialog** service for confirmation prompts. The sample wraps the dialog service in an application interface, and it uses the `ISfDialogService` interface so unit tests can replace dialogs with mocks. Built with .NET 10 and Interactive Server rendering.

## Introduction

This sample shows a complete path from a button click to a Syncfusion dialog. The application never calls the dialog service directly from a page. Instead, it calls `IAppDialogService`, which delegates to `ISfDialogService`. This layering keeps pages simple and lets tests control the dialog result.

The sample also shows the `ISfDialogService` interface that Syncfusion introduced. The interface exposes `ConfirmAsync`, `AlertAsync`, and `PromptAsync`, and it raises the `OnOpen` event that `SfDialogProvider` listens to. Use this sample when you build Blazor applications that need dialogs and unit tests for the code that opens them.

## Project Features

- **Confirmation Dialog** — The Delete button opens a Syncfusion confirmation dialog and returns `true` (OK) or `false` (Cancel).
- **Application Dialog Abstraction** — Pages depend on `IAppDialogService`, not on Syncfusion types, so the dialog behavior can change without changing the pages.
- **Interface-Based Dialog Service** — `ISfDialogService` exposes `ConfirmAsync`, `AlertAsync`, and `PromptAsync`. Components and tests can depend on the interface.
- **Mockable Dialog Interactions** — Unit tests replace `ISfDialogService` with a Moq mock. Tests check the result of a dialog without showing a real dialog.
- **Provider Fallback** — `SfDialogProvider` resolves `ISfDialogService` first and uses `SfDialogService` when the interface is not registered.
- **Single Dialog Provider** — One `SfDialogProvider` in `MainLayout` renders every dialog for the application.
- **Interactive Server Rendering** — Pages declare `@rendermode InteractiveServer` so dialog events run on the server circuit.

## How to Run the Sample

This sample is a single Blazor Web App project with a test project. No separate backend or client configuration is required.

### 1. Prerequisites

- **.NET 10 SDK** ([download](https://dotnet.microsoft.com/en-us/download/dotnet/10.0))
- A code editor (Visual Studio 2022, VS Code with C# extension, or JetBrains Rider)

### 2. Start the Application

Open `DialogSample.slnx` and run the following commands from the solution folder:

```bash
# Restore NuGet packages
dotnet restore DialogSample.slnx

# Build the solution
dotnet build DialogSample.slnx

# Run the application
dotnet run --project DialogSample/DialogSample.csproj
```

### 3. Open in Browser

Navigate to the URL shown in the console output. The Home page loads with the **Delete** button.

## Using the Sample

### Confirmation Dialog

1. Open the Home page (`/`).
2. Click **Delete**. A confirmation dialog appears with the text "Are you sure?" and the title "Confirmation".
3. Click **OK**. The page shows `Deleted`.
4. Click **Cancel** instead. The page shows `Cancelled`.

The button calls `IAppDialogService.ConfirmAsync`. The method waits until the user chooses a button, and then it returns the result.

## Folder Structure

```
DialogSample/
├── DialogSample/                          # Blazor Web App project
│   ├── Components/
│   │   ├── App.razor                      # Root app component; Syncfusion theme & script setup
│   │   ├── Routes.razor                   # Routing configuration
│   │   ├── DialogServiceComponent.razor   # Component with the Delete button
│   │   ├── Layout/
│   │   │   ├── MainLayout.razor           # Layout with the single SfDialogProvider
│   │   │   └── NavMenu.razor              # Navigation menu
│   │   └── Pages/
│   │       ├── Home.razor                 # Page that hosts DialogServiceComponent
│   │       ├── Counter.razor              # Template sample page
│   │       ├── Weather.razor              # Template sample page
│   │       ├── Error.razor                # Global error handler
│   │       └── NotFound.razor             # 404 page
│   ├── Services/
│   │   ├── IAppDialogService.cs           # Application dialog contract
│   │   └── AppDialogService.cs            # Delegates to ISfDialogService
│   ├── wwwroot/
│   │   ├── app.css                        # Custom application styles
│   │   └── lib/                           # Bootstrap client library
│   ├── Program.cs                         # Application startup & DI configuration
│   ├── DialogSample.csproj                # Project file with NuGet package references
│   └── appsettings.json                   # Application settings
├── DialogSample.Tests/                    # xUnit test project
│   ├── DialogServiceTests.cs              # DI registration tests
│   ├── DialogOpenTests.cs                 # Mocked dialog interaction tests
│   ├── DialogProviderInstanceTests.cs     # SfDialogProvider and OnOpen tests
│   └── TestHost.cs                        # Host component that renders SfDialogProvider
└── DialogSample.slnx                      # Solution file
```

## Tech Stack

| Technology | Version | Purpose |
|---|---|---|
| **.NET SDK** | 10.0 | Runtime & tooling |
| **Blazor Web App** | (integrated in .NET 10) | Web framework |
| **Syncfusion.Blazor.Popups** | 36.1.28 | SfDialogService, ISfDialogService, SfDialogProvider |
| **Syncfusion.Blazor.Themes** | 36.1.28 | Bootstrap 5 theme CSS |
| **xUnit** | 2.9.3 | Test framework |
| **bUnit** | 2.13.3 | Blazor component testing |
| **Moq** | 4.21.0 | Mocking `ISfDialogService` and `IAppDialogService` |

## Rendering Modes & Pages

| Page | Route | Render Mode | Purpose |
|---|---|---|---|
| Home | `/` | Interactive Server | Hosts the Delete button and confirmation dialog |
| Counter | `/counter` | Interactive Server | Template sample page |
| Weather | `/weather` | Interactive Server | Template sample page |
| Error | `/Error` | Interactive Server | Global error handler |
| Not Found | `/not-found` | Interactive Server | 404 page |

`Components/App.razor` applies `@rendermode="InteractiveServer"` to `Routes`, so every page runs interactively.

## APIs & Services Used

### ISfDialogService (Syncfusion Interface)

Syncfusion introduced this interface for the Blazor Dialog service. The application registers it in `Program.cs`.

| Member | Returns | Purpose |
|---|---|---|
| `ConfirmAsync(content, title, options?)` | `Task<bool>` | Shows OK and Cancel buttons. Returns `true` for OK and `false` for Cancel. |
| `AlertAsync(content, title, options?)` | `Task` | Shows a message with an OK button. |
| `PromptAsync(content, title, options?)` | `Task<string>` | Shows a text input. Returns the entered text. |
| `OnOpen` | Event | Raised when a dialog is requested. `SfDialogProvider` subscribes to this event to render the dialog. |

### IAppDialogService (Custom Service)

Located in `Services/IAppDialogService.cs`. Pages use this interface to open confirmation dialogs.

| Method | Parameters | Purpose |
|---|---|---|
| `ConfirmAsync(string content, string title)` | content, title | Show a confirmation dialog and return the user's choice |

### Syncfusion Components

| Component | Namespace | Used In | Purpose |
|---|---|---|---|
| `SfDialogProvider` | `Syncfusion.Blazor.Popups` | MainLayout.razor | Renders dialogs requested through the dialog service |
| `SfDialogService` | `Syncfusion.Blazor.Popups` | Program.cs | Default dialog service implementation |
| `ISfDialogService` | `Syncfusion.Blazor.Popups` | AppDialogService.cs, tests | Interface for dialog calls. Use it for injection and mocking. |

## Key Architecture Patterns

### 1. Interface Registration

```csharp
// Program.cs
builder.Services.AddScoped<SfDialogService>();
builder.Services.AddScoped<ISfDialogService>(sp => sp.GetRequiredService<SfDialogService>());

builder.Services.AddScoped<IAppDialogService, AppDialogService>();
```

The concrete `SfDialogService` and the interface `ISfDialogService` resolve to the same instance within a scope. A call through either type reaches the same dialog state, and `SfDialogProvider` sees every dialog request.

Register the interface as a forward to the concrete type. A separate registration, such as `AddScoped<ISfDialogService, SfDialogService>()`, creates a second instance. Dialog calls made on the concrete type then never reach `SfDialogProvider`. The test `Separate_Registration_Does_Not_Show_Dialog_For_Concrete_Caller` covers this case.

### 2. Application Dialog Abstraction

```csharp
// Services/AppDialogService.cs
public class AppDialogService : IAppDialogService
{
    private readonly ISfDialogService dialogService;

    public AppDialogService(ISfDialogService dialogService)
    {
        this.dialogService = dialogService;
    }

    public async Task<bool> ConfirmAsync(string content, string title)
    {
        return await dialogService.ConfirmAsync(content, title);
    }
}
```

Pages depend on `IAppDialogService`. The service depends on `ISfDialogService`. A test can replace either layer.

### 3. Single Dialog Provider

```razor
<!-- Components/Layout/MainLayout.razor -->
<SfDialogProvider @rendermode="InteractiveServer" />
```

The provider appears once in the layout. Every page can open dialogs without adding its own dialog host.

### 4. Provider Fallback

`SfDialogProvider` looks up `ISfDialogService` first. If the interface is not registered, the provider uses `SfDialogService`. Registering the interface, as shown in pattern 1, gives tests a single seam for dialog calls.

### 5. Event-Driven Dialogs

`ISfDialogService` raises `OnOpen` when a dialog is requested. `SfDialogProvider` subscribes to this event and renders the dialog. A test can raise the event with a mock and check the rendered output without calling the real service.

```csharp
mock.Raise(
    x => x.OnOpen += null,
    "Confirm", options, "Are you sure?", "Confirmation",
    new List<TaskCompletionSource<dynamic>>());
```

## Usage Examples

### Confirm Before Deleting a Record

```razor
@page "/records"
@rendermode InteractiveServer
@using DialogSample.Services

@inject IAppDialogService DialogService

<button class="delete-btn" @onclick="DeleteRecord">Delete</button>
<p>@message</p>

@code {
    private string message = string.Empty;

    private async Task DeleteRecord()
    {
        bool confirmed = await DialogService.ConfirmAsync(
            "Are you sure?",
            "Confirmation");

        message = confirmed ? "Deleted" : "Cancelled";
    }
}
```

### Show an Alert Through ISfDialogService

Components that need `AlertAsync` or `PromptAsync` can inject `ISfDialogService` directly.

```razor
@page "/alerts"
@rendermode InteractiveServer
@inject ISfDialogService DialogService

<button @onclick="ShowAlert">Show alert</button>

@code {
    private async Task ShowAlert()
    {
        await DialogService.AlertAsync(
            "Your changes were saved.",
            "Saved");
    }
}
```

### Ask the User for Text

```razor
@page "/rename"
@rendermode InteractiveServer
@inject ISfDialogService DialogService

<button @onclick="Rename">Rename</button>
<p>@name</p>

@code {
    private string name = string.Empty;

    private async Task Rename()
    {
        name = await DialogService.PromptAsync(
            "Enter a new name.",
            "Rename");
    }
}
```

### Mock a Dialog in a Unit Test

```csharp
using Moq;
using DialogSample.Services;
using Syncfusion.Blazor.Popups;
using Xunit;

public class DeleteFlowTests
{
    [Fact]
    public async Task Confirm_Returns_True_When_User_Clicks_OK()
    {
        var dialogMock = new Mock<ISfDialogService>();
        dialogMock
            .Setup(x => x.ConfirmAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DialogOptions?>()))
            .ReturnsAsync(true);

        var service = new AppDialogService(dialogMock.Object);

        bool result = await service.ConfirmAsync("Are you sure?", "Confirmation");

        Assert.True(result);
        dialogMock.Verify(
            x => x.ConfirmAsync("Are you sure?", "Confirmation", It.IsAny<DialogOptions?>()),
            Times.Once);
    }
}
```

The test does not open a real dialog. It checks that `AppDialogService` passes the content and title to the interface and returns the configured result.

## Configuration

### Syncfusion Theme and Script

The Bootstrap 5 theme and the Syncfusion script are added in `Components/App.razor`:

```html
<link href="_content/Syncfusion.Blazor.Themes/bootstrap5.css" rel="stylesheet" />
<script src="_content/Syncfusion.Blazor.Core/scripts/syncfusion-blazor.min.js"></script>
```

To use a different theme, replace `bootstrap5.css` with the theme file you want.

### Service Registration

Syncfusion services are registered in `Program.cs`:

```csharp
builder.Services.AddSyncfusionBlazor();

builder.Services.AddScoped<SfDialogService>();
builder.Services.AddScoped<ISfDialogService>(sp => sp.GetRequiredService<SfDialogService>());

builder.Services.AddScoped<IAppDialogService, AppDialogService>();
```

### Running the Tests

```bash
dotnet test DialogSample.Tests/DialogSample.Tests.csproj
```

The test project covers three areas:

- **DI registration** — checks that `ISfDialogService` resolves to the same instance as `SfDialogService`.
- **Mocked dialog interactions** — replaces `ISfDialogService` or `IAppDialogService` with Moq mocks.
- **Provider behavior** — raises `OnOpen` and checks that `SfDialogProvider` renders the dialog and completes the result task.

### Logging

Logging configuration is in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## Resources

- **Product Page**: [Syncfusion Blazor Components](https://blazor.syncfusion.com/demos/)
- **Documentation**: [Syncfusion Blazor Documentation](https://blazor.syncfusion.com/documentation/introduction)
- **Dialog Component**: [Dialog Documentation](https://blazor.syncfusion.com/documentation/dialog/getting-started)

## Support and feedback

For any other queries, reach our [Syncfusion support team](https://support.syncfusion.com/?utm_source=github&utm_medium=listing&utm_campaign=github-github-documenteditor-examples) or post the queries through the [community forums](https://www.syncfusion.com/forums?utm_source=github&utm_medium=listing&utm_campaign=github-github-documenteditor-examples). 

Request new feature through [Syncfusion feedback portal](https://www.syncfusion.com/feedback?utm_source=github&utm_medium=listing&utm_campaign=github-github-documenteditor-examples). 

## License

This is a commercial product and requires a paid license for possession or use. Syncfusion's licensed software, including this component, is subject to the terms and conditions of [Syncfusion's EULA](https://www.syncfusion.com/license/studio/35.1.37/syncfusion_essential_studio_eula.pdf?utm_source=github&utm_medium=listing&utm_campaign=github-github-documenteditor-examples). You can purchase a license [here](https://www.syncfusion.com/sales/products?utm_source=github&utm_medium=listing&utm_campaign=github-github-documenteditor-examples) or start a free 30-day trial [here](https://www.syncfusion.com/account/manage-trials/start-trials?utm_source=github&utm_medium=listing&utm_campaign=github-github-documenteditor-examples).
