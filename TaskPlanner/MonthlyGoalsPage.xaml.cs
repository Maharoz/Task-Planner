using TaskPlanner.ViewModels;

namespace TaskPlanner;

public partial class MonthlyGoalsPage : ContentPage
{
	public MonthlyGoalsPage(MonthlyGoalsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}
