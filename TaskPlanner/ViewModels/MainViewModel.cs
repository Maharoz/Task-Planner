using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TaskPlanner.Models;
using TaskPlanner.Services;

namespace TaskPlanner.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly FirebaseService _firebaseService;

    public MainViewModel(FirebaseService firebaseService)
    {
        _firebaseService = firebaseService;
        _selectedDate = DateTime.Today;
        // Initial load
        Task.Run(LoadTasks); 
    }

    private DateTime _selectedDate;
    public DateTime SelectedDate 
    {
        get => _selectedDate;
        set 
        {
             if (SetProperty(ref _selectedDate, value))
             {
                 Task.Run(LoadTasks);
             }
        }
    }

    private ObservableCollection<TodoItem> _tasks = new();
    public ObservableCollection<TodoItem> Tasks
    {
        get => _tasks;
        set => SetProperty(ref _tasks, value);
    }

    private string _newTaskTitle = string.Empty;
    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set => SetProperty(ref _newTaskTitle, value);
    }

    public IAsyncRelayCommand LoadTasksCommand => new AsyncRelayCommand(LoadTasks);
    public IAsyncRelayCommand AddTaskCommand => new AsyncRelayCommand(AddTask);
    public IAsyncRelayCommand<TodoItem> UpdateStatusCommand => new AsyncRelayCommand<TodoItem>(UpdateStatus);
    public IAsyncRelayCommand<TodoItem> ToggleTaskCommand => new AsyncRelayCommand<TodoItem>(ToggleTask);
    public IAsyncRelayCommand<TodoItem> DeleteTaskCommand => new AsyncRelayCommand<TodoItem>(DeleteTask);

    private async Task LoadTasks()
    {
        try
        {
            var tasks = await _firebaseService.GetTasksAsync(SelectedDate);
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Tasks.Clear();
                foreach (var task in tasks)
                {
                    Tasks.Add(task);
                }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading tasks: {ex.Message}");
        }
    }

    private async Task AddTask()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle)) return;

        var newTask = new TodoItem
        {
            Title = NewTaskTitle,
            Date = SelectedDate,
            IsCompleted = false
        };

        try 
        {
            await _firebaseService.AddTaskAsync(newTask);
            NewTaskTitle = string.Empty;
            await LoadTasks(); 
        }
        catch (Exception ex)
        {
             System.Diagnostics.Debug.WriteLine($"Error adding task: {ex.Message}");
        }
    }



    private async Task ToggleTask(TodoItem? item)
    {
        if (item == null) return;
        item.IsCompleted = !item.IsCompleted;
        await UpdateStatus(item);
    }

    private async Task UpdateStatus(TodoItem? item)
    {
        if (item == null) return;
        try
        {
             await _firebaseService.UpdateTaskAsync(item);
             // Refresh list to update UI colors if needed
             await LoadTasks();
        }
        catch (Exception ex)
        {
             System.Diagnostics.Debug.WriteLine($"Error updating task: {ex.Message}");
        }
    }

    private async Task DeleteTask(TodoItem? item)
    {
        if (item == null) return;
        try
        {
             bool confirm = await Shell.Current.DisplayAlert("Delete Task", "Are you sure you want to delete this task?", "Yes", "No");
             if (!confirm) return;

             await _firebaseService.DeleteTaskAsync(item.Id);
             await LoadTasks();
        }
        catch (Exception ex)
        {
             System.Diagnostics.Debug.WriteLine($"Error deleting task: {ex.Message}");
        }
    }
}
