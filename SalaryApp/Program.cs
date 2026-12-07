
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Linq;

interface ISalary
{
    decimal GetSalary();
}

class Work
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }

    public Work() { }

    public Work(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public decimal GetPrice()
    {
        return Price;
    }

    public override string ToString()
    {
        return $"{Name} - {Price} грн";
    }
}

class Employee : ISalary, IComparable<Employee>
{
    public string Surname { get; set; } = "";
    public List<Work> Works { get; set; } = new();

    public Employee() { }

    public Employee(string surname)
    {
        Surname = surname;
    }

    public void AddWork(Work work)
    {
        Works.Add(work);
    }

    public decimal GetSalary()
    {
        return Works.Sum(w => w.GetPrice());
    }

    public int CompareTo(Employee? other)
    {
        return string.Compare(Surname, other?.Surname);
    }
}

class Payroll
{
    public List<Work> Works { get; set; } = new();
    public List<Employee> Employees { get; set; } = new();

    public Payroll() { }

    public Payroll(List<Work> works)
    {
        Works = works;
    }

    public void AddWork(Work work)
    {
        Works.Add(work);
    }

    public void AddEmployee(Employee employee)
    {
        Employees.Add(employee);
    }

    public decimal GetTotalSalary()
    {
        return Employees.Sum(e => e.GetSalary());
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string file = "data.json";
        Payroll data = new Payroll();

        if (File.Exists(file))
        {
            data = JsonSerializer.Deserialize<Payroll>(
                File.ReadAllText(file)) ?? new Payroll();
        }

        while (true)
        {
            Console.WriteLine("\nВІДДІЛ РОЗРАХУНКУ ЗАРПЛАТИ");
            Console.WriteLine("1. Додати вид роботи");
            Console.WriteLine("2. Додати працівника");
            Console.WriteLine("3. Додати виконану роботу");
            Console.WriteLine("4. Зарплата за прізвищем");
            Console.WriteLine("5. Загальна сума виплат");
            Console.WriteLine("6. Список працівників");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.Write("Назва роботи: ");
                    string name = Console.ReadLine() ?? "";

                    Console.Write("Вартість роботи: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal price)
                        && price > 0)
                    {
                        data.AddWork(new Work(name, price));
                        Console.WriteLine("Роботу додано!");
                    }
                    else
                        Console.WriteLine("Неправильна вартість!");
                    break;

                case "2":
                    Console.Write("Прізвище працівника: ");
                    string surname = Console.ReadLine() ?? "";

                    data.AddEmployee(new Employee(surname));
                    Console.WriteLine("Працівника додано!");
                    break;

                case "3":
                    Console.Write("Прізвище працівника: ");
                    string search = Console.ReadLine() ?? "";

                    Employee? employee = data.Employees.Find(
                        e => e.Surname.Equals(search,
                        StringComparison.OrdinalIgnoreCase));

                    if (employee == null)
                    {
                        Console.WriteLine("Працівника не знайдено!");
                        break;
                    }

                    if (data.Works.Count == 0)
                    {
                        Console.WriteLine("Спочатку додайте вид роботи!");
                        break;
                    }

                    for (int i = 0; i < data.Works.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {data.Works[i]}");
                    }

                    Console.Write("Номер роботи: ");

                    if (int.TryParse(Console.ReadLine(), out int number)
                        && number > 0 && number <= data.Works.Count)
                    {
                        employee.AddWork(data.Works[number - 1]);
                        Console.WriteLine("Роботу записано!");
                    }
                    else
                        Console.WriteLine("Неправильний номер!");
                    break;

                case "4":
                    Console.Write("Введіть прізвище: ");
                    string find = Console.ReadLine() ?? "";

                    Employee? person = data.Employees.Find(
                        e => e.Surname.Equals(find,
                        StringComparison.OrdinalIgnoreCase));

                    if (person != null)
                        Console.WriteLine($"Зарплата: {person.GetSalary():F2} грн");
                    else
                        Console.WriteLine("Працівника не знайдено!");
                    break;

                case "5":
                    Console.WriteLine(
                        $"Загальна сума: {data.GetTotalSalary():F2} грн");
                    break;

                case "6":
                    data.Employees.Sort();

                    foreach (Employee e in data.Employees)
                    {
                        Console.WriteLine(
                            $"{e.Surname}: {e.GetSalary():F2} грн");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неправильний вибір!");
                    break;
            }

            string json = JsonSerializer.Serialize(data,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(file, json);
        }
    }
}
