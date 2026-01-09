using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework8;


internal class Backpack
{


    public string Color { get; set; }
    public string Brand { get; set; }
    public string Fabric { get; set; }

    private double weight;

    public double Weight
    {
        get { return weight; }
        set
        {
            if (value > 0) weight = value;
            else Console.WriteLine("Вага не може бути мінусовою");
        }
    }

    private double volume;

    public double Volume
    {
        get { return volume; }
        set
        {
            if (value > 0) volume = value;
            else Console.WriteLine("Обсяг не може бути мінусовим");
        }
    }

    private List<Item> content = new List<Item>();

    public event AddItemDelegate eventAddItem;
    public event RemoveItemDelegate eventRemoveItem;
    public event ChangeItemDelegate eventChangeItem;

    private double GetCurrentVolume()
    {
        double sum = 0;
        foreach (var item in content)
        {
            sum += item.Volume;
        }
        return sum;
    }

    public Backpack()
    {
        eventAddItem += delegate (string name, double vol)
        {
            if (GetCurrentVolume() + vol > Volume)
                throw new Exception("Перевищено обсяг рюкзака");

            content.Add(new Item { Name = name, Volume = vol });
            Console.WriteLine($"Додано: {name}");
        };

        eventRemoveItem += delegate (string name)
        {
            content.RemoveAll(i => i.Name == name);
            Console.WriteLine($"Видалено: {name}");
        };

        eventChangeItem += delegate (string name, double vol)
        {
            Item item = content.Find(i => i.Name == name);
            if (item == null) return;

            double used = GetCurrentVolume() - item.Volume;
            if (used + vol > Volume)
                throw new Exception("Перевищено обсяг рюкзака");

            item.Volume = vol;
            Console.WriteLine($"Змінено: {name}");
        };
    }

                public void OnAddItem(string name, double volume)
    {
        if (eventAddItem != null)
            eventAddItem(name, volume);
        else
            throw new NullReferenceException();
    }

    public void OnRemoveItem(string name)
    {
        if (eventRemoveItem != null)
            eventRemoveItem(name);
    }

    public void OnChangeItem(string name, double volume)
    {
        if (eventChangeItem != null)
            eventChangeItem(name, volume);
    }

    public void PrintContent()
    {
        Console.WriteLine("\nВміст рюкзака:");
        if (content.Count == 0)
        {
            Console.WriteLine("Порожній");
            return;
        }

        foreach (var item in content)
        {
            Console.WriteLine($"  {item.Name} — {item.Volume}");
        }

  
    }
}
