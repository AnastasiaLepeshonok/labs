
using System;
using Lab6;

class Program
{
    static void Main()
    {
        Employee manager = new Manager(
            "Петров Иван Васильевич", 45000);

        Employee engineer = new Engineer(
            "Иванова Тамара Евгеньевна", 60000);

        Employee scientist = new Scientist(
            "Сидоров Леонид Аркадьевич", 50000);

        Console.WriteLine("=== Сотрудники предприятия ===");

        ShowEmployee(manager);
        ShowEmployee(engineer);
        ShowEmployee(scientist);

        scientist = new EnglishDecorator(
            scientist, "Экзамен по английскому", "2007");

        scientist = new DegreeDecorator(
            scientist,
            "Бесполезные исследования, требующие инвестиций",
            "Влияние фазы луны на способность хомячков к полётам",
            2015);

        Console.WriteLine("\n=== Дополнительные характеристики ===");
        Console.WriteLine(scientist.GetInfo());

        Console.WriteLine("\n=== Смена банка ===");

        engineer.SalaryStrategy = new GazprombankStrategy();

        ShowEmployee(engineer);

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static void ShowEmployee(Employee employee)
    {
        Console.WriteLine("\n" + employee.GetInfo());
        Console.WriteLine(
            $"Базовая зарплата: {employee.MonthlySalary}");
        Console.WriteLine(
            $"Банк: {employee.SalaryStrategy.GetBankName()}");
        Console.WriteLine(
            $"К выплате: {employee.GetPayout()} руб.");
    }
}
