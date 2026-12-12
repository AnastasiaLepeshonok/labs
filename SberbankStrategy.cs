public class SberbankStrategy : ISalaryStrategy
{
    public decimal CalculatePayout(decimal monthlySalary)
    {
       return monthlySalary * 0.99m;
    }

    public string GetBankName() => "Сбербанк";
}
