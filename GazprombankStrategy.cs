public class GazprombankStrategy : ISalaryStrategy
{
    public decimal CalculatePayout(decimal monthlySalary)
    {
        return monthlySalary * 0.985m;
    }

    public string GetBankName() => "Газпромбанк";
}
