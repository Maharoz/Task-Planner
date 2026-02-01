using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TaskPlanner.Models;

public class MonthlyGoal : ObservableObject
{
    public string Id { get; set; }
    public string Description { get; set; }

    private bool _isAchieved;
    public bool IsAchieved
    {
        get => _isAchieved;
        set => SetProperty(ref _isAchieved, value);
    }

    public int Month { get; set; }
    public int Year { get; set; }
}
