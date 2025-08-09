using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSalary
{
    public delegate void CalcultedSalaryEventHandler(Employee e, decimal Oldsalary);

    internal class CalculateSalary
    {
        public event CalcultedSalaryEventHandler CalcultedSalary;
        public   void EmployeeSalaryCalculated(Employee employee)
        {
            decimal OldSalary=employee.Salary;
           employee.Salary = employee.Salary + 1000;
            if (CalcultedSalary is not null)
                CalcultedSalary.Invoke(employee, OldSalary);
        }
    }
}
