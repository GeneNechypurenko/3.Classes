namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private int stock;

    // ===== Перевантажені конструктори =====
    public Product(string name, decimal price, int stock)
    {
        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    // : this(...) — спочатку виконується основний конструктор, потім тіло цього (тут порожнє)
    public Product(string name, decimal price) : this(name, price, 10) { }

    // Ланцюжок: Product(string) → Product(string, decimal) → Product(string, decimal, int)
    public Product(string name) : this(name, 200) { }

    // ===== Перевантажені методи =====
    public void ApplyDiscount() => this.ApplyDiscount(5);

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

    // ===== Параметри за замовчуванням =====
    public decimal CalculateCost(int quantity = 1, bool express = false)
    {
        decimal cost = this.price * quantity;
        return express ? cost + 150 : cost;
    }

    public void PrintInfo() => Console.WriteLine($"{this.name}: {this.price} грн, на складі {this.stock}");
}
