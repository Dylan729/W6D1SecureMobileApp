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

    private void LoadItem()
    {
        ServiceNameEntry.Text = _item.ServiceName;
        CategoryEntry.Text = _item.Category;
        UsernameEntry.Text = _item.UsernameOrReference;
        NotesEditor.Text = _item.Notes;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        _item.ServiceName = ServiceNameEntry.Text;
        _item.Category = CategoryEntry.Text;
        _item.UsernameOrReference = UsernameEntry.Text;
        _item.Notes = NotesEditor.Text;

        await _service.SaveAccountAsync(_item);
        ResultLabel.Text = "Saved successfully";
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_item.Id != 0)
        {
            await _service.DeleteAccountAsync(_item);
            ResultLabel.Text = "Deleted";
        }
    }
}
