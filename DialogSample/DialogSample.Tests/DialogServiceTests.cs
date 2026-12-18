using Bunit;
using Bunit.Rendering;
using DialogSample.Components;
using DialogSample.Services;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Blazor;
using Syncfusion.Blazor.Popups;
using System.Reflection;
using Xunit;
namespace DialogSample.Tests;

public class DialogServiceTests : BunitContext
{
    public DialogServiceTests()
    {
        Services.AddSyncfusionBlazor();

        Services.AddScoped<SfDialogService>();
        Services.AddScoped<ISfDialogService>(sp => sp.GetRequiredService<SfDialogService>());

        Services.AddScoped<IAppDialogService, AppDialogService>();
    }

    [Fact]
    public void SfDialogService_Resolves_From_DI()
    {
        Assert.NotNull(Services.GetRequiredService<SfDialogService>());
    }

    [Fact]
    public void ISfDialogService_Resolves_From_DI()
    {
        Assert.NotNull(Services.GetRequiredService<ISfDialogService>());
    }

    [Fact]
    public void ISfDialogService_Is_Backed_By_SfDialogService()
    {
        Assert.IsType<SfDialogService>(
            Services.GetRequiredService<ISfDialogService>());
    }

    [Fact]
    public void Concrete_And_Interface_Resolve_To_Same_Instance()
    {
        Assert.Same(
            Services.GetRequiredService<SfDialogService>(),
            Services.GetRequiredService<ISfDialogService>());
    }

    [Fact]
    public void Interface_Registration_Does_Not_Break_SfDialogProvider()
    {
        var cut = Render<TestHost>();

        Assert.Equal(
            "Delete",
            cut.Find("button").TextContent.Trim());
    }

    [Fact]
    public void Component_Should_Render()
    {
        var cut = Render<DialogServiceComponent>();

        Assert.Equal(
            "Delete",
            cut.Find("button").TextContent.Trim());
    }
}
