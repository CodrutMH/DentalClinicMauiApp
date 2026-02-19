using DentalClinic.Mobile.Services;

namespace DentalClinic.Mobile.Pages;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _auth;

    public LoginPage(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;

        UsernameEntry.Text = "admin";
        PasswordEntry.Text = "admin123";
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        var username = UsernameEntry.Text?.Trim() ?? "";
        var password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ErrorLabel.Text = "Completează username și password.";
            ErrorLabel.IsVisible = true;
            return;
        }

        var ok = await _auth.LoginAsync(username, password);
        if (!ok)
        {
            ErrorLabel.Text = "Date invalide.";
            ErrorLabel.IsVisible = true;
            return;
        }

        await Shell.Current.GoToAsync(nameof(HomePage));
    }

   
}
