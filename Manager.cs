namespace Lab6
{
    public class Manager : Employee
    {
        public Manager(string name, decimal monthlySalary)
            : base(name, "Менеджер", monthlySalary)
        {
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Специализация: менеджер";
        }
    }
}