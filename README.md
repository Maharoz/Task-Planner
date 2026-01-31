# Task Planner App

A simple Task Planner application built with .NET MAUI and Firebase.

## Features
- Add new tasks.
- Mark tasks as finished (Finished tasks turn Green).
- Date-wise task organization.
- Realtime synchronization with Firebase.

## Setup Instructions

1. **Clone the repository**
2. **Configure Firebase**
   - Navigate to `TaskPlanner/AppConfig.example.cs`.
   - Rename `AppConfig.example.cs` to `AppConfig.cs` (or create a new `AppConfig.cs` file).
   - Update `BaseUrl` with your Firebase Realtime Database URL.
   ```csharp
   public const string BaseUrl = "https://YOUR-PROJECT.firebaseio.com/";
   ```
3. **Build and Run**
   - Open the solution in Visual Studio or VS Code.
   - Run the project on your desired platform (Android/Windows).

## Tech Stack
- .NET MAUI
- FirebaseDatabase.net
- CommunityToolkit.Mvvm
