using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class OrderEventArg : EventArgs 
    {
        public int OrderID = 0;
        public int OrderPrice = 0;
        public DateTime OrderDate = DateTime.Now;
        public string CustomerName = "";
        public string CustomerEmail = "";

        public OrderEventArg(int OrderID, int OrderPrice, DateTime OrderDate, string CustomerName, string CustomerEmail)
        {
            this.OrderID = OrderID;
            this.OrderPrice = OrderPrice;
            this.OrderDate = OrderDate;
            this.CustomerName = CustomerName;
            this.CustomerEmail = CustomerEmail;
        }
    }
    public class Order
    {
        public event EventHandler<OrderEventArg> NewOrderPlaceed;

        public void PlaceNewOrder(int OrderID,int OrderPrice, DateTime OrderDate,string CustomerName, string CustomerEmail)
        {
            var NewOrder = new OrderEventArg(OrderID, OrderPrice, OrderDate, CustomerName, CustomerEmail);

            NewOrderPlaceed?.Invoke(this, NewOrder);
        }
    }
    public class EmailService
    {
 
        public void SendEmail(Order Order)
        {
            Order.NewOrderPlaceed += HandleSendingEmails;
        }
  
        public void HandleSendingEmails(object Sender, OrderEventArg Order)
        {
            Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("New Email 'Order Placed' With Order Info :");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine($"Email Sent To Email : {Order.CustomerEmail}");
            Console.WriteLine($"Customer Name : {Order.CustomerName}");
            Console.WriteLine($"With OrderID : {Order.OrderID}");
            Console.WriteLine($"Total Price : {Order.OrderPrice}");
            Console.WriteLine($"Order Date : {Order.OrderDate}");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

        }
    }
    public class SMSService
    {
 
        public void SendSMS(Order Order)
        {
            Order.NewOrderPlaceed += HandleSendingSMS;
        }
  
        public void HandleSendingSMS(object Sender, OrderEventArg Order)
        {
            Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("New SMS 'Order Placed' With Order Info :");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine($"SMS Sent To  : {Order.CustomerName}");
            Console.WriteLine($"Email Sent To Email : {Order.CustomerEmail}");
            Console.WriteLine($"With OrderID : {Order.OrderID}");
            Console.WriteLine($"Total Price : {Order.OrderPrice}");
            Console.WriteLine($"Order Date : {Order.OrderDate}");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

        }
    }
    public class ShippingService
    {
 
        public void Shipping(Order Order)
        {
            Order.NewOrderPlaceed += HandleShipping;
        }
  
        public void HandleShipping(object Sender, OrderEventArg Order)
        {
            Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("New Shipping For Order Info :");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine($"Customer Name : {Order.CustomerName}");
            Console.WriteLine($"With OrderID : {Order.OrderID}");
            Console.WriteLine($"Total Price : {Order.OrderPrice}");
            Console.WriteLine($"Order Date : {Order.OrderDate}");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
    
            Order Order1 = new Order();
            Order Order2 = new Order();

            EmailService EmailService = new EmailService();
            SMSService SMSService = new SMSService();
            ShippingService ShippingService = new ShippingService();

              
            EmailService.SendEmail(Order1);
            EmailService.SendEmail(Order2);
            SMSService.SendSMS(Order1);
            SMSService.SendSMS(Order2);
            ShippingService.Shipping(Order1);
            ShippingService.Shipping(Order2);

            Order1.PlaceNewOrder(1, 100, DateTime.Now, "Alnoor", "alnoormahmooud92@gmail.com");

            Order2.PlaceNewOrder(7, 1500, DateTime.Now, "Ali", "aloba92@gmail.com");

            Console.ReadKey();
        }
    }
}
