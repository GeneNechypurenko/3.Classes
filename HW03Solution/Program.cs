/*
    ======================================================================================================================================
                             ДОМАШНЄ ЗАВДАННЯ 03 тема: top-level statements, класи, простори імен, перевантаження
    ======================================================================================================================================
*/

//  1. Чому без using Shop; програма не скомпілюється?
using Shop;                                           // Product і User — у Product.cs і User.cs

// ===================================== РІВЕНЬ 1 =====================================

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Product firstProduct = ReadProduct(1);
Product secondProduct = ReadProduct(2);

decimal revenue = 0;
for (int i = 0; i < 2; i++)
{
    Console.Write($"Скільки продати «{firstProduct.GetName()}»: ");
    revenue += Checkout(firstProduct, int.Parse(Console.ReadLine() ?? "0"));
    Console.Write($"Скільки продати «{secondProduct.GetName()}»: ");
    revenue += Checkout(secondProduct, int.Parse(Console.ReadLine() ?? "0"));
}

firstProduct.Restock(10);
Console.WriteLine($"Виручка: {revenue} грн");
firstProduct.PrintInfo();
secondProduct.PrintInfo();

// ===================================== РІВЕНЬ 2 =====================================

Product headphones = new Product("Навушники", 2000);  // стандартна партія: залишок 10
//  3. У якому порядку виконуються конструктори, коли створюємо new User("Олена")?
User olena = new User("Олена");                       // новий користувач: баланс 0
olena.TopUp(5000);

headphones.ApplyDiscount("BLACKFRIDAY");              // перевантаження ApplyDiscount(string)
headphones.PrintInfo();                               // останній покупець: ще не купували

bool success = olena.Buy(headphones);                 // quantity = 1 за замовчуванням
Console.WriteLine(success ? "Покупка успішна" : "Покупку відхилено");
success = olena.Buy(headphones, quantity: 2);
Console.WriteLine(success ? "Покупка успішна" : "Покупку відхилено");

olena.PrintInfo();
headphones.PrintInfo();

// Рівень 1: введення одного товару
Product ReadProduct(int number)
{
    Console.Write($"Назва товару {number}: ");
    string name = Console.ReadLine() ?? "";
    Console.Write("Ціна, грн: ");
    int price = int.Parse(Console.ReadLine() ?? "0");
    Console.Write("Залишок на складі: ");
    int stock = int.Parse(Console.ReadLine() ?? "0");
    return new Product(name, price, stock);
}

// Рівень 1: продаж; повертає суму продажу або 0
decimal Checkout(Product product, int quantity)
{
    if (product.Sell(quantity))
    {
        decimal sum = product.GetPrice() * quantity;
        Console.WriteLine($"Продано: {product.GetName()} x{quantity} = {sum} грн");
        return sum;
    }
    Console.WriteLine($"Недостатньо на складі: {product.GetName()} (є {product.GetStock()}, потрібно {quantity})");
    return 0;
}

/*
    1. Клас User використовує Product без жодного using, а в Program.cs без using Shop; програма не скомпілюється. Чому так?
       Як ще можна звернутися до Product у Program.cs без using?
    2. Поле soldCount ніде не ініціалізоване, і програма працює. А локальна змінна без значення не компілюється. Чому з полем так
       можна? Що станеться, якщо в конструкторі замість this.name = name; написати name = name;?
    3. (Рівень 2) У якому порядку виконуються конструктори, коли створюємо new User("Олена")? Навіщо : this(...), якщо можна просто
       скопіювати присвоєння полів у другий конструктор?
    4. (Рівень 2) Що саме передає User.Buy у product.RegisterBuyer(this)? Чому поле lastBuyer має тип User?, і що виведе PrintInfo
       для товару, який ще ніхто не купував?

    ВІДПОВІДІ НА ЧАСТИНУ «ПОЯСНИ» (еталон для розбору)

    1. Program.cs — код верхнього рівня, він належить до глобального простору імен, а Product оголошено в просторі імен Shop.
       Щоб використовувати класи з іншого простору імен, його підключають через using, інакше компілятор не знайде тип (CS0246).
       User і Product оголошено в тому самому просторі імен Shop, тому один бачить одного без using. Без using до класу можна
       звернутися за повним ім'ям: Shop.Product laptop = new Shop.Product(...).

    2. Поля отримують значення за замовчуванням під час створення об'єкта: числа — 0, bool — false, посилання — null. Тому
       soldCount дорівнює 0 і без ініціалізації. Локальні змінні значень за замовчуванням не мають, тому компілятор вимагає
       присвоєння перед використанням. Рядок name = name; присвоїть параметр самому собі: усередині конструктора ім'я name
       означає параметр, бо він «затуляє» поле. Поле залишиться null, компілятор видасть попередження (присвоєння змінної самій
       собі і поле string, що лишилося null), а GetName() потім поверне null. this.name явно вказує на поле об'єкта.

    3. Спочатку виконується конструктор User(string, decimal) з аргументами ("Олена", 0): присвоює ім'я і баланс. Потім — тіло
       конструктора User(string), яке тут порожнє. : this(...) залишає логіку створення в одному місці: якщо в основний
       конструктор щось додати (перевірку, лічильник), короткий конструктор отримає це автоматично. Скопійовані присвоєння
       довелося б виправляти в кожному конструкторі, і рано чи пізно вони б розійшлися.

    4. this — посилання на поточний об'єкт, тобто на того користувача, для якого викликали Buy. Товар отримує посилання на саму
       Олену, а не на копію. Поле має тип User?, бо товар, який ще ніхто не купував, не має покупця, і null тут — нормальне
       значення: ? каже про це компілятору. Для такого товару lastBuyer?.GetName() не викликає метод і дає null, а ?? підставляє
       «ще не купували». Без ?. виклик GetName() для null-посилання кинув би NullReferenceException.

*/
