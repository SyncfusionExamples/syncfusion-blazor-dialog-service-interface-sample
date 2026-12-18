using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Blazor;
using Syncfusion.Blazor.Popups;
using Xunit;

namespace DialogSample.Tests;

public class DialogProviderInstanceTests : BunitContext
{
    private const string Content = "Provider-instance-check";

    public DialogProviderInstanceTests()
    {
        Services.AddSyncfusionBlazor();
        JSInterop.Mode = JSRuntimeMode.Loose;
        
    }

    [Fact]
    public void Separate_Registration_Gives_Caller_A_Different_Instance_Than_Provider()
    {
        Services.AddScoped<SfDialogService>();
        Services.AddScoped<ISfDialogService, SfDialogService>();

        Assert.NotSame(
            Services.GetRequiredService<SfDialogService>(),
            Services.GetRequiredService<ISfDialogService>());
    }

    [Fact]
    public async Task Forwarded_Registration_Shows_Dialog_For_Concrete_Caller()
    {
        Services.AddScoped<SfDialogService>();
        Services.AddScoped<ISfDialogService>(sp => sp.GetRequiredService<SfDialogService>());
        SetRendererInfo(new RendererInfo("Server", true));
        var cut = Render<TestProviderHost>();

        _ = Services.GetRequiredService<SfDialogService>().AlertAsync(Content, "Title");

        await cut.WaitForAssertionAsync(() => Assert.Contains(Content, cut.Markup));
    }

    [Fact]
    public async Task Separate_Registration_Does_Not_Show_Dialog_For_Concrete_Caller()
    {
        Services.AddScoped<SfDialogService>();
        Services.AddScoped<ISfDialogService, SfDialogService>();
        SetRendererInfo(new RendererInfo("Server", true));
        var cut = Render<TestProviderHost>();

        _ = Services.GetRequiredService<SfDialogService>().AlertAsync(Content, "Title");

        await Task.Delay(500);
        Assert.DoesNotContain(Content, cut.Markup);
    }

    [Fact]
    public async Task Mock_Raising_OnOpen_Makes_Provider_Show_Dialog()
    {
        var mock = new Moq.Mock<ISfDialogService>();
        Services.AddSingleton(mock.Object);
        SetRendererInfo(new RendererInfo("Server", true));
        var cut = Render<TestProviderHost>();

        mock.Raise(
            x => x.OnOpen += null,
            "Confirm", ConfirmOptions(), Content, "Title",
            new List<TaskCompletionSource<dynamic>>());

        await cut.WaitForAssertionAsync(() => Assert.Contains(Content, cut.Markup));
    }

    [Fact]
    public async Task Fake_Raising_OnOpen_Shows_Dialog_And_Completes_Task_On_Ok()
    {
        var fake = new FakeDialogService();
        Services.AddSingleton<ISfDialogService>(fake);
        SetRendererInfo(new RendererInfo("Server", true));
        var cut = Render<TestProviderHost>();
        var task = new TaskCompletionSource<dynamic>();

        fake.RaiseOpen("Confirm", Content, "Title", new List<TaskCompletionSource<dynamic>> { task });

        await cut.WaitForAssertionAsync(() => Assert.Contains(Content, cut.Markup));
        var ok = cut.FindAll("button").First(b => b.TextContent.Trim() == "OK");
        await ok.ClickAsync();

        Assert.True(await task.Task.WaitAsync(TimeSpan.FromSeconds(2)));
    }

    private static DialogOptions ConfirmOptions() => new()
    {
        Height = "auto", Width = "auto", CssClass = string.Empty, ZIndex = 1000, CloseOnEscape = true,
        Position = new PositionDataModel { X = "center", Y = "center" },
        PrimaryButtonOptions = new DialogButtonOptions(),
        CancelButtonOptions = new DialogButtonOptions()
    };

    private class FakeDialogService : ISfDialogService
    {
        public event Action<string, DialogOptions, string, string, List<TaskCompletionSource<dynamic>>>? OnOpen;

        public void RaiseOpen(string type, string content, string title, List<TaskCompletionSource<dynamic>> tasks)
            => OnOpen?.Invoke(type, ConfirmOptions(), content, title, tasks);

        public Task<bool> ConfirmAsync(string content, string title, DialogOptions? options = null) => Task.FromResult(true);
        public Task AlertAsync(string content, string title, DialogOptions? options = null) => Task.CompletedTask;
        public Task<string> PromptAsync(string content, string title, DialogOptions? options = null) => Task.FromResult(string.Empty);
    }

    private class TestProviderHost : Microsoft.AspNetCore.Components.ComponentBase
    {
        protected override void BuildRenderTree(Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder builder)
        {
            builder.OpenComponent<SfDialogProvider>(0);
            builder.CloseComponent();
        }
    }
}
