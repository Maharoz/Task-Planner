using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TaskPlanner.Models;
using TaskPlanner.Services;

namespace TaskPlanner.ViewModels;

public partial class MonthlyGoalsViewModel : ObservableObject
{
    private readonly FirebaseService _firebaseService;

    public MonthlyGoalsViewModel(FirebaseService firebaseService)
    {
        _firebaseService = firebaseService;
        _currentDate = DateTime.Today;
        Task.Run(LoadGoals);
    }

    private DateTime _currentDate;
    // We expose Month/Year for UI display, but keep track of a Date object for ease of manipulation
    public string CurrentMonthDisplay => _currentDate.ToString("MMMM yyyy");

    public IAsyncRelayCommand PreviousMonthCommand => new AsyncRelayCommand(async () => {
        _currentDate = _currentDate.AddMonths(-1);
        OnPropertyChanged(nameof(CurrentMonthDisplay));
        await LoadGoals();
    });

    public IAsyncRelayCommand NextMonthCommand => new AsyncRelayCommand(async () => {
        _currentDate = _currentDate.AddMonths(1);
        OnPropertyChanged(nameof(CurrentMonthDisplay));
        await LoadGoals();
    });

    private ObservableCollection<MonthlyGoal> _goals = new();
    public ObservableCollection<MonthlyGoal> Goals
    {
        get => _goals;
        set => SetProperty(ref _goals, value);
    }

    [ObservableProperty]
    private bool _isBusy;

    private string _newGoalDescription = string.Empty;
    public string NewGoalDescription
    {
        get => _newGoalDescription;
        set => SetProperty(ref _newGoalDescription, value);
    }

    public IAsyncRelayCommand LoadGoalsCommand => new AsyncRelayCommand(LoadGoals);
    public IAsyncRelayCommand AddGoalCommand => new AsyncRelayCommand(AddGoal);
    public IAsyncRelayCommand<MonthlyGoal> UpdateImplCommand => new AsyncRelayCommand<MonthlyGoal>(UpdateGoal);
    public IAsyncRelayCommand<MonthlyGoal> ToggleGoalCommand => new AsyncRelayCommand<MonthlyGoal>(ToggleGoal);
    public IAsyncRelayCommand<MonthlyGoal> DeleteGoalCommand => new AsyncRelayCommand<MonthlyGoal>(DeleteGoal);

    private async Task LoadGoals()
    {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var goals = await _firebaseService.GetGoalsAsync(_currentDate.Year, _currentDate.Month);
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    // Optimize: Create observable collection from list directly to avoid multiple change notifications
                    Goals = new ObservableCollection<MonthlyGoal>(goals);
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading goals: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
    }

    private async Task AddGoal()
    {
        if (string.IsNullOrWhiteSpace(NewGoalDescription))
        {
            await Shell.Current.DisplayAlert("Validation Error", "Please enter a valid goal description.", "OK");
            return;
        }

        var newGoal = new MonthlyGoal
        {
            Description = NewGoalDescription,
            Month = _currentDate.Month,
            Year = _currentDate.Year,
            IsAchieved = false
        };

        try 
        {
            await _firebaseService.AddGoalAsync(newGoal);
            NewGoalDescription = string.Empty;
            await LoadGoals(); 
        }
        catch (Exception ex)
        {
             System.Diagnostics.Debug.WriteLine($"Error adding goal: {ex.Message}");
        }
    }



    private async Task ToggleGoal(MonthlyGoal? item)
    {
        if (item == null) return;
        item.IsAchieved = !item.IsAchieved;
        await UpdateGoal(item);
    }

    private async Task UpdateGoal(MonthlyGoal? item)
    {
        if (item == null) return;
        try
        {
             await _firebaseService.UpdateGoalAsync(item);
             // Do NOT reload goals here; it causes an infinite loop with CheckBox binding
             // await LoadGoals();
        }
        catch (Exception ex)
        {
             System.Diagnostics.Debug.WriteLine($"Error updating goal: {ex.Message}");
        }
    }

    private async Task DeleteGoal(MonthlyGoal? item)
    {
        if (item == null) return;
        try
        {
             bool confirm = await Shell.Current.DisplayAlert("Delete Goal", "Are you sure you want to delete this goal?", "Yes", "No");
             if (!confirm) return;

             await _firebaseService.DeleteGoalAsync(item.Id);
             await LoadGoals();
        }
        catch (Exception ex)
        {
             System.Diagnostics.Debug.WriteLine($"Error deleting goal: {ex.Message}");
        }
    }
}
