using CommunityToolkit.Mvvm.ComponentModel;

namespace HybridWebViewIssue;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string CurrentState { get; set; } = "Loading";

    public async Task InitializeAsync()
    {
        CurrentState = "Loading";
        await Task.Delay(3000);
        CurrentState = "Success";
    }
}