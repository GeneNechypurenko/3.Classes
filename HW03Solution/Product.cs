// Файл Product.cs
namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private int stock;
    //  2. Чому поле soldCount можна не ініціалізувати, а локальну змінну — ні?
    private int soldCount;
    //  4. Чому поле lastBuyer має тип User?
    private User? lastBuyer;                          // рівень 2

    //  2. ... Що станеться, якщо замість this.name = name; написати name = name;?
    public Product(string name, decimal price, int stock)
    {
        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    // Рівень 2: стандартна партія
    public Product(string name, decimal price) : this(name, price, 10) { }

    public string GetName() => this.name;
    public decimal GetPrice() => this.price;
    public int GetStock() => this.stock;
    public int GetSoldCount() => this.soldCount;

    public bool Sell(int quantity)
    {
        if (quantity > this.stock)
        {
            return false;
        }
        this.stock -= quantity;
        this.soldCount += quantity;
        return true;
    }

    public void Restock(int quantity) => this.stock += quantity;

    // Рівень 2
    public void RegisterBuyer(User user) => this.lastBuyer = user;

    public void ApplyDiscount(int percent)
    {
        this.price = this.price * (100 - percent) / 100;
    }

    public void ApplyDiscount(string promoCode)
    {
        int percent = promoCode switch
        {
            "WINTER10" => 10,
            "BLACKFRIDAY" => 30,
            _ => 0
        };
        this.ApplyDiscount(percent);
    }

    //  4. ... Що виведе PrintInfo для товару, який ще ніхто не купував?
    public void PrintInfo() =>
        Console.WriteLine($"{this.name} | {this.price} грн | на складі: {this.stock} | продано: {this.soldCount} | " +
                          $"останній покупець: {this.lastBuyer?.GetName() ?? "ще не купували"}");
}
