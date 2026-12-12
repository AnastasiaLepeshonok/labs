using System;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public class DegreeDecorator : EmployeeDecorator
    {
        public string ScienceField { get; set; }
        public string ThesisTopic { get; set; }
        public int DefenseYear { get; set; }

        public DegreeDecorator(Employee employee, string scienceField, string thesisTopic, int defenseYear)
            : base(employee)
        {
            ScienceField = scienceField;
            ThesisTopic = thesisTopic;
            DefenseYear = defenseYear;
        }

        public override string GetInfo()
        {
            return base.GetInfo() +
                   $", Учёная степень (область: {ScienceField}, тема: {ThesisTopic}, год: {DefenseYear})";
        }
    }
}
