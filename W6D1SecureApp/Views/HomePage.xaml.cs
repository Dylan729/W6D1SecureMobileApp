using SecureApp.Models;
using SecureApp.Services;

namespace SecureApp.Views;

public partial class HomePage : ContentPage
{
    private readonly AccountService _service = new AccountService();

    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var selected = AccountsCollectionView.SelectedItem as AccountName;

        if (selected == null)
        {
            await DisplayAlertAsync("Delete", "Please select an account first.", "OK");
            return;
        }

        // Ask user for PIN
        string enteredPin = await DisplayPromptAsync(
            "Secure PIN Required",
            "Enter the PIN to delete this account:",
            "Delete",
            "Cancel",
            maxLength: 10,
            keyboard: Keyboard.Numeric);

        if (enteredPin == null)
            return; // User cancelled

        // Retrieve stored PIN
        var storedPin = await SecureStorage.Default.GetAsync($"pin_{selected.Id}");

        if (storedPin != enteredPin)
        {
            await DisplayAlertAsync("Error", "Incorrect PIN.", "OK");
            return;
        }

        // Delete from SQLite
        await _service.DeleteAccountAsync(selected);

        // Delete sensitive PIN
        SecureStorage.Default.Remove($"pin_{selected.Id}");

        await DisplayAlertAsync("Deleted", "Account deleted successfully.", "OK");

        // Navigate back to HomePage
        await Shell.Current.GoToAsync("..");

    }



    private void OnAddClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new AccountDetailPage(null));
    }

    private void OnAccountSelected(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection.FirstOrDefault() as AccountName;

        if (selected == null)
            return;

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        AccountsCollectionView.ItemsSource = await _service.GetAccountsAsync();
    }

}
