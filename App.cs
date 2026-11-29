namespace Lab10;

public sealed class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState) =>
        new(CreateNavigation(Preferences.ContainsKey("Name") ? new Page1() : new MainPage()));

    internal static NavigationPage CreateNavigation(Page root) => new(root)
    {
        BarBackgroundColor = Color.FromArgb("#512BD4"),
        BarTextColor = Colors.White
    };
}
