using System.ComponentModel;

namespace Lab10;

public sealed class Book : INotifyPropertyChanged
{
    private int quantity;

    public int Id { get; init; }
    public string Title { get; init; } = "";
    public int Price { get; init; }
    public string ImageUrl { get; init; } = "";
    public string info { get; init; } = "";
    public int Stock { get; init; }

    public int quant
    {
        get => quantity;
        set
        {
            if (quantity == value)
                return;

            quantity = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(quant)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
