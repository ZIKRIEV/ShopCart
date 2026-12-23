Catalog catalog = new Catalog();

while (true)
{
    Console.WriteLine("1. Добавить товар");
    Console.WriteLine("2. Список товаров");
    Console.WriteLine("0. Выход");

    string choice = Console.ReadLine();

    if (choice == "0")
        break;

    if (choice == "1")
    {
        Console.Write("Название: ");
        string name = Console.ReadLine();

        Console.Write("Цена: ");

        if (decimal.TryParse(Console.ReadLine(), out decimal price)
            && price > 0 && !string.IsNullOrWhiteSpace(name))
        {
            catalog.AddProduct(name, price);
            Console.WriteLine("Товар добавлен");
        }
        else
            Console.WriteLine("Ошибка ввода");
    }

    if (choice == "2")
    {
        foreach (Product p in catalog.GetProducts())
        {
            Console.WriteLine($"{p.Id}. {p.Name} - {p.Price} руб.");
        }
    }
}