namespace Lab10;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private async void Login_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        button.IsEnabled = false;
        try
        {
            string user = Username.Text?.Trim() ?? "";
            if (await ShopDatabase.LoginAsync(user, Password.Text ?? ""))
            {
                Preferences.Set("Name", user);
                Password.Text = "";
                Window.Page = App.CreateNavigation(new Page1());
            }
            else
            {
                await DisplayAlert("Alert", "Wrong username or password", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Alert", ex.Message, "OK");
        }
        finally
        {
            button.IsEnabled = true;
        }
    }
}
