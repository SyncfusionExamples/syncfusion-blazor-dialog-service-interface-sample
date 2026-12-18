public interface IAppDialogService
{
    Task<bool> ConfirmAsync(string content, string title);
}