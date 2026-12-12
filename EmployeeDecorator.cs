using System;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public abstract class EmployeeDecorator : Employee
    {
        protected Employee _employee;

        public EmployeeDecorator(Employee employee)
            : base(employee.Name, employee.Position, employee.MonthlySalary)
        {
            _employee = employee;
        }

        public override string GetInfo()
        {
            return _employee.GetInfo();
        }
    }
}
