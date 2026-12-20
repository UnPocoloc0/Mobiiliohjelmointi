using BookDemo.Views;

namespace BookDemo;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(AddBookPage), typeof(AddBookPage));
	}
}
