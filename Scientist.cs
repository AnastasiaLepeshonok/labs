namespace Lab6
{
    public class Scientist : Employee
    {
        public Scientist(string name, decimal monthlySalary)
            : base(name, "Научный сотрудник", monthlySalary)
        {
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Специализация: научный сотрудник";
        }
    }
}