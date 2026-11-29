using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab10;

internal static class ShopDatabase
{
    private static async Task<SqlConnection> OpenAsync()
    {
        using var file = await FileSystem.OpenAppPackageFileAsync("sqlserver.txt");
        using var reader = new StreamReader(file);
        string connectionString = (await reader.ReadToEndAsync()).Trim();
        if (connectionString.Length == 0)
        {
            if (!OperatingSystem.IsWindows())
                throw new InvalidOperationException("Set a SQL Server connection in Resources/Raw/sqlserver.txt.");

            connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Lab10;Integrated Security=True;Encrypt=False;Connect Timeout=5";
        }

        var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync();
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    internal static async Task<bool> LoginAsync(string user, string password)
    {
        if (user.Length == 0 || password.Length == 0)
            return false;

        await using var connection = await OpenAsync();
        using var command = new SqlCommand("""
            SELECT TOP (1) 1 FROM dbo.usertable WHERE username = @user AND userpass = @pass;
            """, connection);
        command.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = user;
        command.Parameters.Add("@pass", SqlDbType.VarChar, 50).Value = password;
        return await command.ExecuteScalarAsync() is not null;
    }

    internal static async Task<List<Book>> GetBooksAsync(int category)
    {
        await using var connection = await OpenAsync();
        using var command = new SqlCommand("""
            SELECT Id, title, price, image, description, bookquantity
            FROM dbo.book WHERE cata = @category ORDER BY Id;
            """, connection);
        command.Parameters.Add("@category", SqlDbType.Int).Value = category;

        var books = new List<Book>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            books.Add(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.IsDBNull(1) ? "" : reader.GetString(1),
                Price = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                ImageUrl = reader.IsDBNull(3) ? "" : reader.GetString(3),
                info = reader.IsDBNull(4) ? "" : reader.GetString(4),
                Stock = reader.IsDBNull(5) ? 0 : reader.GetInt32(5)
            });
        }

        return books;
    }

    internal static async Task<int> BuyAsync(string customer, IReadOnlyList<Book> books)
    {
        if (string.IsNullOrWhiteSpace(customer) || books.Count == 0)
            throw new InvalidOperationException("A customer and at least one book are required.");

        await using var connection = await OpenAsync();
        using var transaction = connection.BeginTransaction();

        using var order = new SqlCommand("""
            INSERT INTO dbo.bookorder (custname, total)
            OUTPUT INSERTED.Id VALUES (@customer, 0);
            """, connection, transaction);
        order.Parameters.Add("@customer", SqlDbType.VarChar, 50).Value = customer;
        int orderId = (int)(await order.ExecuteScalarAsync())!;

        int total = 0;
        foreach (var book in books.OrderBy(book => book.Id))
        {
            using var line = new SqlCommand("""
                UPDATE dbo.book SET bookquantity = bookquantity - @quantity
                WHERE Id = @book AND bookquantity >= @quantity AND price = @price;
                IF @@ROWCOUNT <> 1 THROW 50001, 'Stock or price changed. Return to the catalog and try again.', 1;

                INSERT INTO dbo.orderline (itemname, itemquant, itemprice, orderid)
                VALUES (@title, @quantity, @price, @orderId);
                """, connection, transaction);
            line.Parameters.Add("@book", SqlDbType.Int).Value = book.Id;
            line.Parameters.Add("@quantity", SqlDbType.Int).Value = book.quant;
            line.Parameters.Add("@price", SqlDbType.Int).Value = book.Price;
            line.Parameters.Add("@title", SqlDbType.VarChar, 50).Value = book.Title;
            line.Parameters.Add("@orderId", SqlDbType.Int).Value = orderId;
            await line.ExecuteNonQueryAsync();
            total = checked(total + book.quant * book.Price);
        }

        using var update = new SqlCommand("""
            UPDATE dbo.bookorder SET total = @total WHERE Id = @id;
            """, connection, transaction);
        update.Parameters.Add("@total", SqlDbType.Int).Value = total;
        update.Parameters.Add("@id", SqlDbType.Int).Value = orderId;
        await update.ExecuteNonQueryAsync();
        transaction.Commit();
        return total;
    }
}
