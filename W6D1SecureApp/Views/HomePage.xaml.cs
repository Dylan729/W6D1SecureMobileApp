using W6D1SecureApp.Models;
using W6D1SecureApp.Services;

namespace W6D1SecureApp.Views;

public partial class HomePage : ContentPage
{
    private readonly AccountService _service = new AccountService();

    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AccountDetailPage(new AccountName()));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        AccountsCollectionView.SelectedItem = null;
        AccountsCollectionView.ItemsSource = await _service.GetAccountsAsync();
    }

    private async void OnAccountSelected(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection.FirstOrDefault() as AccountName;
        if (selected == null)
            return;

        await Navigation.PushAsync(new AccountDetailPage(selected));
    }
}