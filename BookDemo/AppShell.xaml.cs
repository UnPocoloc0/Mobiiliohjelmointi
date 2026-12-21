using BookDemo.Views;

namespace BookDemo;

public partial class AppShell : Shell
{
	public AppShell(IServiceProvider services)
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(AddBookPage), typeof(AddBookPage));
		Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));

		Items.Add(new ShellContent
		{
			Title = "Kirjat",
				Content = services.GetRequiredService<MainPage>()
		});
	}
}
