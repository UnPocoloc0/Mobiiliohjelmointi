using Microsoft.Extensions.DependencyInjection;

namespace HorrorMovieApp;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}

//namespace HorrorMovieApp;

//public partial class App : Application
//{
//    public App()
//    {
//        InitializeComponent();
//    }

//    protected override Window CreateWindow(IActivationState? activationState)
//    {
//        var window = new Window(new AppShell());

//#if WINDOWS
//        // Tyypillinen moderni puhelinleveys/korkeus loogisina pikseleinä (DIP)
//        window.Width = 412;
//        window.Height = 915;

//        // Halutessasi voit lukita myös min/max-koon, ettei ikkuna venähdä vahingossa
//        window.MinimumWidth = 412;
//        window.MaximumWidth = 412;
//        window.MinimumHeight = 915;
//        window.MaximumHeight = 915;
//#endif

//        return window;
//    }
//}