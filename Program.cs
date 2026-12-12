
using System;
using Lab6;

class Program
{
    static void Main()
    {
        Employee emp = new Employee("Иванов И.И.", "Лаборант", 50000);

        Console.WriteLine("=== Обычный сотрудник ===");
        Console.WriteLine(emp.GetInfo());
        Console.WriteLine($"К выплате ({emp.SalaryStrategy.GetBankName()}): {emp.GetPayout()} руб.\n");

        emp = new EnglishDecorator(emp, "IELTS", "12.05.2024");

        Console.WriteLine("=== Сотрудник со знанием английского ===");
        Console.WriteLine(emp.GetInfo());
        Console.WriteLine($"К выплате ({emp.SalaryStrategy.GetBankName()}): {emp.GetPayout()} руб.\n");

        emp = new DegreeDecorator(
            emp,
            "Физика",
            "Квантовые эффекты в наноструктурах",
            2022
        );

        Console.WriteLine("=== Сотрудник с английским и учёной степенью ===");
        Console.WriteLine(emp.GetInfo());
        Console.WriteLine($"К выплате ({emp.SalaryStrategy.GetBankName()}): {emp.GetPayout()} руб.\n");

        emp.SalaryStrategy = new GazprombankStrategy();

        Console.WriteLine("=== Сменили банк ===");
        Console.WriteLine(emp.GetInfo());
        Console.WriteLine($"К выплате ({emp.SalaryStrategy.GetBankName()}): {emp.GetPayout()} руб.");

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
