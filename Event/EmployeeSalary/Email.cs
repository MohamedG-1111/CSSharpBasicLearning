using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSalary
{
    internal class Email
    {
        public Email() { }
        public void SendEmail(Employee e,decimal salary)
        {
            Console.WriteLine($"Send to {e.Email}");
            Console.WriteLine("Subject : ");
            Console.WriteLine($"              {e.Name} Your Old Salary {salary} , Will be Update to {e.Salary}");
        }
        
    }
}
