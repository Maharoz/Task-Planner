using TaskPlanner.ViewModels;

namespace TaskPlanner;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
    

}
