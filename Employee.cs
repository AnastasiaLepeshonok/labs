
namespace Lab6
{
    public class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal MonthlySalary { get; set; }

        public Employee(string name, string position, decimal monthlySalary)
        {
            Name = name;
            Position = position;
            MonthlySalary = monthlySalary;
        }

        public virtual string GetInfo()
        {
            return $"Должность: {Position}, ФИО: {Name}";
        }

        public ISalaryStrategy SalaryStrategy { get; set; } = new SberbankStrategy();

        public decimal GetPayout()
        {
            return SalaryStrategy.CalculatePayout(MonthlySalary); 
        }
    }
}
