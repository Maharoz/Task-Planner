using Firebase.Database;
using Firebase.Database.Query;
using TaskPlanner.Models;

namespace TaskPlanner.Services;

public class FirebaseService
{
    private readonly FirebaseClient _client;
    
    public FirebaseService()
    {
        _client = new FirebaseClient(AppConfig.BaseUrl);
    }

    public async Task<List<TodoItem>> GetTasksAsync(DateTime date)
    {
        var items = await _client
            .Child("tasks")
            .OnceAsync<TodoItem>();

        return items
            .Select(x => 
            {
                x.Object.Id = x.Key;
                return x.Object;
            })
            .Where(x => x.Date.Date == date.Date)
            .ToList();
    }

    public async Task AddTaskAsync(TodoItem item)
    {
        await _client
            .Child("tasks")
            .PostAsync(item);
    }

    public async Task UpdateTaskAsync(TodoItem item)
    {
        // When updating, we need the Key (Id). 
        // Note: PostAsync creates a key, PutAsync updates data at a specific path.
        if (string.IsNullOrEmpty(item.Id)) return;

        await _client
            .Child("tasks")
            .Child(item.Id)
            .PutAsync(item);
    }
    
    // Optional: Delete
    public async Task DeleteTaskAsync(string id)
    {
         if (string.IsNullOrEmpty(id)) return;
         
         await _client
            .Child("tasks")
            .Child(id)
            .DeleteAsync();
    }

    // Goals Features
    public async Task<List<MonthlyGoal>> GetGoalsAsync(int year, int month)
    {
        var items = await _client
            .Child("goals")
            .OnceAsync<MonthlyGoal>();

        return items
            .Select(x => 
            {
                x.Object.Id = x.Key;
                return x.Object;
            })
            .Where(x => x.Year == year && x.Month == month)
            .ToList();
    }

    public async Task AddGoalAsync(MonthlyGoal item)
    {
        await _client
            .Child("goals")
            .PostAsync(item);
    }

    public async Task UpdateGoalAsync(MonthlyGoal item)
    {
        if (string.IsNullOrEmpty(item.Id)) return;

        await _client
            .Child("goals")
            .Child(item.Id)
            .PutAsync(item);
    }

    public async Task DeleteGoalAsync(string id)
    {
         if (string.IsNullOrEmpty(id)) return;
         await _client
            .Child("goals")
            .Child(id)
            .DeleteAsync();
    }
}
