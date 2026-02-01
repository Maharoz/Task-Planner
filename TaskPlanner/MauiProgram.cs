using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;

namespace TaskPlanner;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
            // Initialize the .NET MAUI Community Toolkit 
            .UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
            builder.Logging.AddDebug();
#endif
        
        builder.Services.AddSingleton<Services.FirebaseService>();
        
        builder.Services.AddTransient<ViewModels.MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        builder.Services.AddTransient<ViewModels.MonthlyGoalsViewModel>();
        builder.Services.AddTransient<MonthlyGoalsPage>();

        return builder.Build();
    }
}
