using TaskPlanner.ViewModels;

namespace TaskPlanner;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
    
    private async void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
       if (sender is CheckBox cb && cb.BindingContext is Models.TodoItem item)
       {
           if (BindingContext is MainViewModel vm)
           {
                // We need to call a method in VM to save the status
                // Since I didn't expose a Command for this specifically taking the item, I'll use the one I created?
                // Wait, I created UpdateStatus(TodoItem item) which is [RelayCommand] -> UpdateStatusCommand
                
                if (vm.UpdateStatusCommand.CanExecute(item))
                {
                    await vm.UpdateStatusCommand.ExecuteAsync(item);
                }
           }
       }
    }
}
