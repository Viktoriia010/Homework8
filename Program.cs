namespace Homework8;

public delegate void AddItemDelegate(string name, double volume);
public delegate void RemoveItemDelegate(string name);
public delegate void ChangeItemDelegate(string name, double volume);

class Item
{
    public string Name { get; set; }
    public double Volume { get; set; }
}


internal class Program
{
    static void Main(string[] args)
    {
        Backpack backpack = new Backpack();

        backpack.Color = "Чорний";
        backpack.Brand = "Nike";
        backpack.Fabric = "Поліестер";
        backpack.Volume = 10;

        try
        {
            Console.WriteLine("Додавання предметів: ");
            backpack.OnAddItem("Книга", 3);
            backpack.OnAddItem("Пляшка", 2);
            backpack.OnAddItem("Куртка", 4);

            backpack.PrintContent();

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }

        try
        {
            Console.WriteLine("\nЗміна предмета: ");
            backpack.OnChangeItem("Книга", 1);
            backpack.PrintContent();


        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }

        Console.WriteLine("\nВидалення предмета: ");
        backpack.OnRemoveItem("Куртка");
        backpack.PrintContent();

    }
}
