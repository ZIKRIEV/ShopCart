Catalog catalog = new Catalog();

while (true)
{
    Console.WriteLine("\nИнтернет-магазин");
    Console.WriteLine("1. Добавить товар");
    Console.WriteLine("2. Список товаров");
    Console.WriteLine("3. Изменить цену");
    Console.WriteLine("4. Изменить название");
    Console.WriteLine("5. Удалить товар");
    Console.WriteLine("0. Выход");

    string choice = Console.ReadLine() ?? "";

    if (choice == "0")
        break;

    if (choice == "1")
    {
        Console.Write("Название: ");
        string name = Console.ReadLine() ?? "";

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
    else if (choice == "2")
    {
        if (catalog.GetProducts().Count == 0)
            Console.WriteLine("Список пуст");

        foreach (Product p in catalog.GetProducts())
        {
            Console.WriteLine($"{p.Id}. {p.Name} - {p.Price} руб.");
        }
    }
    else if (choice == "3" || choice == "4" || choice == "5")
    {
        Console.Write("Введите ID товара: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Неверный ID");
            continue;
        }

        if (choice == "3")
        {
            Console.Write("Новая цена: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal price)
                && catalog.ChangePrice(id, price))
                Console.WriteLine("Цена изменена");
            else
                Console.WriteLine("Ошибка цены или ID");
        }

        if (choice == "4")
        {
            Console.Write("Новое название: ");
            string name = Console.ReadLine() ?? "";

            if (catalog.ChangeName(id, name))
                Console.WriteLine("Название изменено");
            else
                Console.WriteLine("Ошибка названия или ID");
        }

        if (choice == "5")
        {
            if (catalog.DeleteProduct(id))
                Console.WriteLine("Товар удален");
            else
                Console.WriteLine("Товар не найден");
        }
    }
    else
        Console.WriteLine("Неверный пункт меню");
}