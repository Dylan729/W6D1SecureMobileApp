using SecureApp.Models;
using SecureApp.Services;

namespace SecureApp.Views;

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
        var storedPin = await SecureStorage.GetAsync($"pin_{_item.Id}");
        SecurePinEntry.Text = storedPin;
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
            await SecureStorage.SetAsync($"pin_{_item.Id}", SecurePinEntry.Text);
        }
        ResultLabel.Text = "Saved successfully";
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        // Ask the user to confirm deletion
        bool confirm = await DisplayAlertAsync(
            "Delete Account",
            "Are you sure you want to delete this account?",
            "Delete",
            "Cancel");

        if (!confirm)
            return; // User cancelled

        if (_item.Id != 0)
        {
            // Delete from SQLite
            await _service.DeleteAccountAsync(_item);

            // Delete sensitive PIN from SecureStorage
            SecureStorage.Default.Remove($"pin_{_item.Id}");

            ResultLabel.Text = "Deleted";
        }
    }


}
