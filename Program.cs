using System;
using System.Collections.Generic;
using System.IO;

// Базовый класс
public abstract class AudioVideoAppliance
{
    private string _brand;
    private double _price;

    public string Brand
    {
        get { return _brand; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название бренда не может отсутствовать");
            if (value.Length > 50)
                throw new ArgumentException("Имя бренда не должно  превышать 50 символов");
            _brand = value.Trim();
        }
    }

    public double Price
    {
        get { return _price; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Цена должна быть больше 0");
            if (value > 1000000)
                throw new ArgumentException("Цена не должна превышать 1,000,000");
            _price = Math.Round(value, 2);
        }
    }

    protected AudioVideoAppliance(string brand = "Unknown", double price = 300.0)
    {
        Brand = brand;
        Price = price;
    }

    public virtual void Print()
    {
        Console.WriteLine("Household Appliance:");
        Console.WriteLine($"  Brand: {Brand}");
        Console.WriteLine($"  Price: ${Price:F2}");
    }

    public virtual void Input()
    {
        while (true)
        {
            try
            {
                Console.Write("Введите brand: ");
                Brand = Console.ReadLine();
                break;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        while (true)
        {
            try
            {
                Console.Write("Enter price ($): ");
                if (double.TryParse(Console.ReadLine(), out double price))
                {
                    Price = price;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

// Класс телевизор
public class Televizor : AudioVideoAppliance
{
    private int _model;
    private int _diagonal;
    private bool _smartcontrol;

    public int Model
    {
        get { return _model; }
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("номер модели должен быть между 0 and 100 ");
            _model = value;
        }
    }

    public int Diagonal
    {
        get { return _diagonal; }
        set
        {
            if (value < 32 || value > 85)
                throw new ArgumentException("диагональ тв должна быть между 32 и 85 ");
            _diagonal = value;
        }
    }

    public bool Smartcontrol
    {
        get { return _smartcontrol; }
        set { _smartcontrol = value; }
    }

    public Televizor(string brand = "Unknown", double price = 30000.0,
                         int model = 7, int diagonal = 40, bool smartcontrol = false)
        : base(brand, price)
    {
        Model = model;
        Diagonal = diagonal;
        Smartcontrol = smartcontrol;
    }

    public override void Print()
    {
        Console.WriteLine("Washing Machine:");
        base.Print();
        Console.WriteLine($"  Модель : {Model} ");
        Console.WriteLine($"  Диагональ : {Diagonal} см");
        Console.WriteLine($"  Умный контроль: {(Smartcontrol ? "да" : "нет ")}");
    }

    public override void Input()
    {
        base.Input();

        while (true)
        {
            try
            {
                Console.Write("Введите модель (0-100): ");
                if (int.TryParse(Console.ReadLine(), out int model))
                {
                    Model = model;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Enter a valid number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        while (true)
        {
            try
            {
                Console.Write("Введите размер диагонали (32-85): ");
                if (int.TryParse(Console.ReadLine(), out int diagonal))
                {
                    Diagonal = diagonal;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Enter a valid number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        while (true)
        {
            Console.Write("Умный контроль (1 - Yes, 0 - No): ");
            string input = Console.ReadLine();
            if (input == "1")
            {
                Smartcontrol = true;
                break;
            }
            else if (input == "0")
            {
                Smartcontrol = false;
                break;
            }
            Console.WriteLine("Invalid input. Enter 1 for Yes or 0 for No: ");
        }
    }
}

// Класс Посудомоечная машина
public class Radio : AudioVideoAppliance
{
    private string _model;
    private int _stations;
    private int _volna;
    private bool _hasDisplay;

    public string Model
    {
        get { return _model; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Model cannot be null or empty");
            if (value.Length > 30)
                throw new ArgumentException("Model cannot exceed 30 characters");
            _model = value.Trim();
        }
    }

    public int Stations
    {
        get { return _stations; }
        set
        {
            if (value < 4 || value > 10)
                throw new ArgumentException("Station must be between 4 and 10");
            _stations = value;
        }
    }

    public int Volna
    {
        get { return _volna; }
        set
        {
            if (value < 80 || value > 150)
                throw new ArgumentException("Water usage must be between 8 and 15 l/cycle");
            _volna = value;
        }
    }

    public bool HasDisplay
    {
        get { return _hasDisplay; }
        set { _hasDisplay = value; }
    }

    public Radio(string brand = "Unknown", double price = 300.0,
                     string model = "Standard", int stations = 8,
                     int volna = 100, bool hasDisplay = false)
        : base(brand, price)
    {
        Model = model;
        Stations = stations;
        Volna = volna;
        HasDisplay = hasDisplay;
    }

    public override void Print()
    {
        Console.WriteLine("Dishwasher:");
        base.Print();
        Console.WriteLine($"  Model: {Model}");
        Console.WriteLine($"  Радио станций : {Stations}");
        Console.WriteLine($"  Длинна радио волны: {Volna} м");
        Console.WriteLine($"  Has display: {(HasDisplay ? "Yes" : "No")}");
    }

    public override void Input()
    {
        base.Input();

        while (true)
        {
            try
            {
                Console.Write("Enter model: ");
                Model = Console.ReadLine();
                break;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        while (true)
        {
            try
            {
                Console.Write("Enter колличество станций (4-10, even number): ");
                if (int.TryParse(Console.ReadLine(), out int stations))
                {
                    Stations = stations;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Enter a valid number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        while (true)
        {
            try
            {
                Console.Write("Enter длинна волны (80-150)м : ");
                if (int.TryParse(Console.ReadLine(), out int volna))
                {
                    Volna = volna;
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Enter a valid number.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        while (true)
        {
            Console.Write("Has display? (1 - Yes, 0 - No): ");
            string input = Console.ReadLine();
            if (input == "1")
            {
                HasDisplay = true;
                break;
            }
            else if (input == "0")
            {
                HasDisplay = false;
                break;
            }
            Console.WriteLine("Invalid input. Enter 1 for Yes or 0 for No: ");
        }
    }
}

// Класс для управления устройствами
public class ApplianceManager
{
    private List<AudioVideoAppliance> _appliances = new List<AudioVideoAppliance>();

    public IReadOnlyList<AudioVideoAppliance> Appliances
    {
        get { return _appliances.AsReadOnly(); }
    }

    public int ApplianceCount
    {
        get { return _appliances.Count; }
    }

    public void AddAppliance(AudioVideoAppliance appliance)
    {
        if (appliance == null)
            throw new ArgumentNullException(nameof(appliance), "Appliance cannot be null");

        _appliances.Add(appliance);
    }

    public bool RemoveAppliance(int index)
    {
        if (index < 0 || index >= _appliances.Count)
            return false;

        _appliances.RemoveAt(index);
        return true;
    }

    public AudioVideoAppliance GetAppliance(int index)
    {
        if (index < 0 || index >= _appliances.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range");

        return _appliances[index];
    }

    public void PrintAllAppliances()
    {
        if (_appliances.Count == 0)
        {
            Console.WriteLine("No appliances in the list.");
            return;
        }

        for (int i = 0; i < _appliances.Count; i++)
        {
            Console.WriteLine($"--- Appliance #{i + 1} ---");
            _appliances[i].Print();
            Console.WriteLine("------------------------");
        }
    }
}
// Основная программа
class Program
{
    static void Main(string[] args)
    {
        ApplianceManager manager = new ApplianceManager();
        int choice;

        do
        {
            Console.WriteLine("\n=== Main Menu ===");
            Console.WriteLine("1. Add Televizor");
            Console.WriteLine("2. Add Radio");
            Console.WriteLine("3. Print All Appliances");
            Console.WriteLine("4. Run Unit Tests");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    AddTelevizor(manager);
                    break;
                case 2:
                    AddRadio(manager);
                    break;
                case 3:
                    Console.WriteLine("\n=== List of Appliances ===");
                    manager.PrintAllAppliances();
                    break;
                //case 4:
                //    RunUnitTests();
                //    break;
                case 0:
                    Console.WriteLine("Exiting program...");
                    break;
                default:
                    Console.WriteLine("Invalid choice! Please try again.");
                    break;
            }
        } while (choice != 0);

        Console.WriteLine("Thank you for using the program!");
    }

    static void AddTelevizor(ApplianceManager manager)
    {
        var tv = new Televizor();
        tv.Input();
        manager.AddAppliance(tv);
        Console.WriteLine("Washing machine added successfully!");
    }

    static void AddRadio(ApplianceManager manager)
    {
        var rd = new Radio();
        rd.Input();
        manager.AddAppliance(rd);
        Console.WriteLine("Radio added successfully!");
    }

}
