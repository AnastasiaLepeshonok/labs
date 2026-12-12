
namespace Lab6
{
    public class DegreeDecorator : EmployeeDecorator
    {
        public string ScienceArea { get; set; }
        public string DissertationTopic { get; set; }
        public int GraduationYear { get; set; }

        public DegreeDecorator(
            Employee employee,
            string scienceArea,
            string dissertationTopic,
            int graduationYear) : base(employee)
        {
            ScienceArea = scienceArea;
            DissertationTopic = dissertationTopic;
            GraduationYear = graduationYear;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $", Учёная степень: {ScienceArea}, " +
                   $"Тема диссертации: {DissertationTopic}, " +
                   $"Год защиты: {GraduationYear}";
        }
    }
}
