using Syncfusion.Blazor.Popups;

namespace DialogSample.Services;

public class AppDialogService : IAppDialogService
{
    private readonly ISfDialogService dialogService;

    public AppDialogService(ISfDialogService dialogService)
    {
        this.dialogService = dialogService;
    }

    public async Task<bool> ConfirmAsync(
        string content,
        string title)
    {
        return await dialogService.ConfirmAsync(
            content,
            title);
    }
}
