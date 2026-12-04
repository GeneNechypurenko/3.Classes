// Один клас — один файл: ім'я файлу збігається з ім'ям класу
namespace Shop;                                       // простір імен для всього файлу

internal class Product                                // internal — видимий у межах проєкту (за замовчуванням)
{
    private string name;
    private decimal price;
    private int stock;
    private int soldCount;                            // не ініціалізоване: за замовчуванням 0

    public Product(string name, decimal price, int stock)
    {
        // this.name — поле об'єкта, name — параметр конструктора
        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    // Тіло-вираз: метод з одного виразу записують через =>
    public string GetName() => this.name;
    public int GetStock() => this.stock;

    public void Restock(int quantity)
    {
        this.stock += quantity;
    }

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

    public void PrintInfo() =>
        Console.WriteLine($"{this.name}: {this.price} грн, на складі {this.stock}, продано {this.soldCount}");
}
