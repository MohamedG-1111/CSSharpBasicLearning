using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSalary 
{ 

    internal class Sms
    {
        public Sms() { }
        public void SendSMS(Employee e, decimal salary)
        {
            Console.WriteLine($"Send to {e.Phone}");
            Console.WriteLine("Content : ");
            Console.WriteLine($"              {e.Name} Your Old Salary {salary} , Will be Update to {e.Salary}");
        }
    }
}
