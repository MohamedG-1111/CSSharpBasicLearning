using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_responsibilty_principle
{
    internal class OnlineStore
    {
        public void AddProduct() { Console.WriteLine("Product added."); }

        public void RemoveProduct() { Console.WriteLine("Product removed."); }

        public void CalculateDiscount() { Console.WriteLine("Discount calculated."); }

        public void ProcessPayment() { Console.WriteLine("Payment processed."); }

        public void SendInvoiceEmail() { Console.WriteLine("Invoice email sent."); }

        public void GenerateSalesReport() { Console.WriteLine("Sales report generated."); }

        public void TrackShipment() { Console.WriteLine("Shipment tracked."); }

        public void RegisterUser() { Console.WriteLine("User registered."); }

        public void AuthenticateUser() { Console.WriteLine("User authenticated."); }

        public void LogActivity() { Console.WriteLine("Activity logged."); }












    }
}
