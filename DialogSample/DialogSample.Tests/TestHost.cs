using DialogSample.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Syncfusion.Blazor.Popups;

namespace DialogSample.Tests;

/// <summary>
/// Test host component that wraps the DialogServiceComponent for testing
/// </summary>
public class TestHost : ComponentBase
{
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<SfDialogProvider>(0);
        builder.CloseComponent();

        builder.OpenComponent<DialogServiceComponent>(1);
        builder.CloseComponent();
    }
}
