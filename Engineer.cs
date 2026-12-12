namespace Lab6
{
    public class Engineer : Employee
    {
        public Engineer(string name, decimal monthlySalary)
            : base(name, "Инженер", monthlySalary)
        {
        }

        public override string GetInfo()
        {
            return base.GetInfo() + ", Специализация: инженер";
        }
    }
}