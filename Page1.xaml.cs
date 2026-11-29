namespace Lab10;

public partial class Page1 : ContentPage
{
    private readonly List<Book> cart = [];
    private BookCata? displayedCategory;
    private int queryVersion;
    private bool catalogShown;

    public Page1()
    {
        InitializeComponent();
        string[] names = ["Science Books", "Programming Books", "Math Books", "IT Books", "General Books", "Data Books"];
        var categories = names.Select((name, index) => new BookCata
        {
            cataTitle = name, cata = index + 1, ImageUrl = $"b{index + 1}.png"
        }).ToArray();
        Categories.ItemsSource = categories;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!catalogShown)
        {
            catalogShown = true;
            Categories.SelectedItem = ((BookCata[])Categories.ItemsSource)[0];
        }
        else if (displayedCategory is not null)
        {
            _ = LoadBooksAsync(displayedCategory);
        }
    }

    private async void CategoryChanged(object sender, SelectionChangedEventArgs e)
    {
        displayedCategory = e.CurrentSelection.FirstOrDefault() as BookCata;
        if (displayedCategory is not null)
            await LoadBooksAsync(displayedCategory);
    }

    private async Task LoadBooksAsync(BookCata category)
    {
        int request = ++queryVersion;
        Books.ItemsSource = null;
        try
        {
            var books = await ShopDatabase.GetBooksAsync(category.cata);
            if (request == queryVersion)
                Books.ItemsSource = books;
        }
        catch (Exception ex)
        {
            if (request == queryVersion)
                await DisplayAlert("Alert", ex.Message, "OK");
        }
    }

    private async void BookSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not Book book)
            return;

        Books.SelectedItem = null;
        if (book.Stock < 1)
        {
            await DisplayAlert("Alert", "This book is out of stock.", "OK");
            return;
        }

        int index = cart.FindIndex(item => item.Id == book.Id);
        if (index < 0)
        {
            book.quant = 1;
            cart.Add(book);
        }
        else
        {
            book.quant = Math.Clamp(cart[index].quant, 1, book.Stock);
            cart[index] = book;
        }

        await Navigation.PushAsync(new Page2(cart));
    }
}


