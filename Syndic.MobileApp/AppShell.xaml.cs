using Syndic.MobileApp.Views;

namespace Syndic.MobileApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		
		Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
	}
}
