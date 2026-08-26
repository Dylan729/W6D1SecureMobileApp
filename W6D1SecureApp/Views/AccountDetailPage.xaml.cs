using W6D1SecureApp.Models;
using W6D1SecureApp.Services;

namespace W6D1SecureApp.Views;


public partial class AccountDetailPage : ContentPage
{
    private readonly AccountService _service = new AccountService();
    private AccountName _item;

    public AccountDetailPage(AccountName? item)
    {
        InitializeComponent();
        _item = item ?? new AccountName();
        LoadItem();
    }

    private async void LoadItem()
    {
        ServiceNameEntry.Text = _item.ServiceName;
        CategoryEntry.Text = _item.Category;
        UsernameEntry.Text = _item.UsernameOrReference;
        NotesEditor.Text = _item.Notes;

        // Load sensitive PIN securely
        // Guarded: on Android, a stale encryption key (e.g. after a
        // redeploy without a full uninstall) makes SecureStorage.GetAsync
        // throw instead of returning null, which otherwise crashes here
        // with an unhandled exception before Delete is even clicked.
        try
        {
            var storedPin = await SecureStorage.GetAsync($"pin_{_item.Id}");
            SecurePinEntry.Text = storedPin;
        }
        catch
        {
            SecurePinEntry.Text = string.Empty;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        _item.ServiceName = ServiceNameEntry.Text;
        _item.Category = CategoryEntry.Text;
        _item.UsernameOrReference = UsernameEntry.Text;
        _item.Notes = NotesEditor.Text;

        await _service.SaveAccountAsync(_item);

        if (!string.IsNullOrWhiteSpace(SecurePinEntry.Text))
        {
            try
            {
                await SecureStorage.SetAsync($"pin_{_item.Id}", SecurePinEntry.Text);
            }
            catch
            {
                // ignore SecureStorage write errors
            }
        }

        ResultLabel.Text = "Saved successfully";
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_item.Id == 0)
        {
            // Nothing saved yet - just leave the page
            await Navigation.PopAsync();
            return;
        }

        string? storedPin = null;
        try
        {
            storedPin = await SecureStorage.GetAsync($"pin_{_item.Id}");
        }
        catch
        {
            storedPin = null;
        }

        string enteredPin = await DisplayPromptAsync(
            "Confirm PIN",
            "Enter the PIN for this account to delete it:",
            accept: "Delete",
            cancel: "Cancel",
            maxLength: 20,
            keyboard: Keyboard.Numeric);

        if (enteredPin == null) // user tapped Cancel
            return;

        if (string.IsNullOrEmpty(storedPin) || enteredPin != storedPin)
        {
            await DisplayAlertAsync("Incorrect PIN", "That PIN doesn't match. Account not deleted.", "OK");
            return;
        }

        await _service.DeleteAccountAsync(_item);

        try
        {
            SecureStorage.Default.Remove($"pin_{_item.Id}");
        }
        catch
        {
            // ignore SecureStorage remove errors
        }

        ResultLabel.Text = "Deleted";

        await Navigation.PopAsync();
    }
}