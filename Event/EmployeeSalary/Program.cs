namespace EmployeeSalary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Email email = new Email();
            Sms sms = new Sms();
            CalculateSalary calculateSalary = new CalculateSalary();
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Ali", Salary = 5000, Email = "ali@example.com", Phone = "0100000001" },
                new Employee { Id = 2, Name = "Sara", Salary = 5500, Email = "sara@example.com", Phone = "0100000002" },
                new Employee { Id = 3, Name = "Omar", Salary = 6000, Email = "omar@example.com", Phone = "0100000003" },
                new Employee { Id = 4, Name = "Mona", Salary = 5200, Email = "mona@example.com", Phone = "0100000004" },
                new Employee { Id = 5, Name = "Hani", Salary = 5800, Email = "hani@example.com", Phone = "0100000005" }
            };
            calculateSalary.CalcultedSalary += email.SendEmail;
            calculateSalary.CalcultedSalary += sms.SendSMS;
            foreach (Employee employee in employees)
            {
                calculateSalary.EmployeeSalaryCalculated(employee);
                Console.WriteLine("===============================");
                Thread.Sleep(1000);
            }
            Console.ReadLine();
        }
    }
}
