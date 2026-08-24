using SecureApp.Models;
using SecureApp.Services;

namespace SecureApp.Views;

public partial class HomePage : ContentPage
{
    private readonly AccountService _service = new AccountService();

    public HomePage()
    {
        InitializeComponent();
        LoadAccounts();
    }

    private async void LoadAccounts()
    {
        AccountsList.ItemsSource = await _service.GetAccountsAsync();
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new AccountDetailPage(null));
    }

    private void OnAccountSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is AccountName item)
        {
            Navigation.PushAsync(new AccountDetailPage(item));
        }
    }
}
