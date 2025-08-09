namespace Queue
{
    internal class Program
    {
        static void Main(string[] args)
        {
        Queue<CustomerService> customers = new Queue<CustomerService>();  
        Queue<CustomerService> customersShow = new Queue<CustomerService>();  
        while(true)
            {
                Console.WriteLine("1. Add New Customer  \r\n2. Serve First Customer  \r\n3. Show Queue  \r\n4. Exit\r\n");
                Console.Write("Enter your chocie : ");
                int.TryParse(Console.ReadLine(), out int res);
                switch(res)
                {
                    case 1:
                        Console.Write("Enter Name : ");
                        string name=Console.ReadLine()??"No Name";
                        CustomerService service = new CustomerService(name);
                        customers.Enqueue(service);
                   
                        break;
                    case 2:
                        if (customers.Count > 0)
                        {
                            CustomerService serviceEnd = customers.Dequeue();
                            Console.WriteLine($"Service {serviceEnd.Id} with Name {serviceEnd.Name} Finihed");

                        }
                        else
                            Console.WriteLine("No Customers");
                      
                        break;
                    case 3:
                        Queue<CustomerService> al=new
                            Queue<CustomerService>(customers);
                        if (al.Count == 0)
                        {
                            Console.WriteLine("No customer\n");
                        }
                        else
                        {
                            //while (al.Count > 0)
                            //{
                            //    CustomerService serviceShow = al.Dequeue();
                            //    Console.WriteLine($"Service {serviceShow.Id} with Name {serviceShow.Name} not Finihed");
                            //}
                            foreach(CustomerService item in customers)
                            {
                                Console.WriteLine($"Service {item.Id} with Name {item.Name} not Finihed");
                            }
                            Console.WriteLine(" ================================= ");
                            
                        }
                       
                        break;
                     case 4:
             
                        return;

                }
            } 
        }
    }
    class CustomerService
    {
        public string Name { get; set; }
      private static int _id=0;
        public int Id { get; }
        public CustomerService() { }
        public CustomerService(string name) 
        {
        Name = name;
          Id = ++_id;
        }

    }
}
