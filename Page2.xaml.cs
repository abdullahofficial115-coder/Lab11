namespace Lab10;

public partial class Page2 : ContentPage
{
    private readonly List<Book> cart;
    private bool buying;

    public Page2(List<Book> books)
    {
        InitializeComponent();
        cart = books;
        Cart.ItemsSource = cart;
    }

    private void Decrease_Clicked(object sender, EventArgs e)
    {
        if (!buying && ((Button)sender).BindingContext is Book book && book.quant > 0)
            book.quant--;
    }

    private void Increase_Clicked(object sender, EventArgs e)
    {
        if (!buying && ((Button)sender).BindingContext is Book book && book.quant < book.Stock)
            book.quant++;
    }

    private async void Buy_Clicked(object sender, EventArgs e)
    {
        if (buying)
            return;

        var selected = cart.Where(book => book.quant > 0).ToArray();
        if (selected.Length == 0)
        {
            await DisplayAlert("Alert", "Select at least one book.", "OK");
            return;
        }

        var button = (Button)sender;
        button.IsEnabled = HomeButton.IsEnabled = false;
        buying = true;
        try
        {
            int total = await ShopDatabase.BuyAsync(Preferences.Get("Name", ""), selected);
            Cart.ItemsSource = null;
            cart.Clear();
            await DisplayAlert("Alert", $"Thank You for your purchase you need to pay {total} SR", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Alert", ex.Message, "OK");
        }
        finally
        {
            buying = false;
            button.IsEnabled = HomeButton.IsEnabled = true;
        }
    }

    protected override bool OnBackButtonPressed() => buying || base.OnBackButtonPressed();

    private void Home_Clicked(object sender, EventArgs e)
    {
        Preferences.Remove("Name");
        Preferences.Remove("Pass");
        cart.Clear();
        Window.Page = App.CreateNavigation(new MainPage());
    }
}
