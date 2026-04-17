namespace Syndic.MobileApp.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Add service call logic here
        await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        // Go to Register Page
    }
}
