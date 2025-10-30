using System;
using System.Collections.Generic;
using System.Linq;

public class Apteka
{
    public string Name { get; set; }
    public List<Lekarstva> LekarstvaList { get; set; }

    public Apteka(string name)
    {
        Name = name;
        LekarstvaList = new List<Lekarstva>();
    }

    // Метод для добавления лекарства в аптеку
    public void AddLekarstvo(Lekarstva lekarstvo)
    {
        LekarstvaList.Add(lekarstvo);
    }

    // Метод для получения полной информации об аптеке
    public string GetInfo()
    {
        string lekarstvaInfo = string.Join(", ", LekarstvaList.Select(l => l.GetInfo()));
        return $"Аптека: {Name}, {lekarstvaInfo}";
    }

    // Метод для выяснения стоимости самого дорогого лекарства
    public int MaxPrice()
    {
        return LekarstvaList.Max(l => l.Stoimost);
    }

    // Метод для нахождения общей стоимости всех лекарств
    public int TotalPrice()
    {
        return LekarstvaList.Sum(l => l.Stoimost);
    }
}

public class Lekarstva
{
    public string Name { get; set; }
    public int Stoimost { get; set; }

    public Lekarstva(string name, int stoimost)
    {
        Name = name;
        Stoimost = stoimost;
    }

    // Метод для получения информации о лекарстве
    public string GetInfo()
    {
        return $"Название лекарства: {Name}, Стоимость: {Stoimost}";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введите название 1 аптеки");
        var apteka1 = new Apteka(Console.ReadLine());
        string lek1 = "";
        int lek1_c = 0;
        Console.WriteLine("Введите название лекарства");
        lek1 = Convert.ToString(Console.ReadLine());
        Console.WriteLine($"Введите цену {lek1}");
        lek1_c = Convert.ToInt32(Console.ReadLine());
        apteka1.AddLekarstvo(new Lekarstva(lek1, lek1_c));
        
        Console.WriteLine("Введите название 2 аптеки");
        var apteka2 = new Apteka(Console.ReadLine());
        string lek2 = "";
        int lek2_c = 0;
        Console.WriteLine("Введите название лекарства");
        lek2 = Convert.ToString(Console.ReadLine());
        Console.WriteLine($"Введите цену {lek2}");
        lek2_c = Convert.ToInt32(Console.ReadLine());
        apteka2.AddLekarstvo(new Lekarstva(lek2, lek2_c));

        Console.WriteLine("Введите название 3 аптеки");
        var apteka3 = new Apteka(Console.ReadLine());
        string lek3 = "";
        int lek3_c = 0;
        Console.WriteLine("Введите название лекарства");
        lek3 = Convert.ToString(Console.ReadLine());
        Console.WriteLine($"Введите цену {lek3}");
        lek3_c = Convert.ToInt32(Console.ReadLine());
        apteka3.AddLekarstvo(new Lekarstva(lek3, lek3_c));

        Console.WriteLine(apteka1.GetInfo());
        Console.WriteLine($"Самая дорогая стоимость лекарства в аптеке {apteka1.Name}: {apteka1.MaxPrice()}");
        Console.WriteLine($"Общая стоимость всех лекарств в аптеке {apteka1.Name}: {apteka1.TotalPrice()}");

        Console.WriteLine(apteka2.GetInfo());
        Console.WriteLine($"Самая дорогая стоимость лекарства в аптеке {apteka2.Name}: {apteka2.MaxPrice()}");
        Console.WriteLine($"Общая стоимость всех лекарств в аптеке {apteka2.Name}: {apteka2.TotalPrice()}");

        Console.WriteLine(apteka3.GetInfo());
        Console.WriteLine($"Самая дорогая стоимость лекарства в аптеке {apteka3.Name}: {apteka3.MaxPrice()}");
        Console.WriteLine($"Общая стоимость всех лекарств в аптеке {apteka3.Name}: {apteka3.TotalPrice()}");
    }
}
