using System;
using System.Collections.Generic;

namespace OrderManagementSystem
{
    public interface IOrder
    {
        void ProcessOrder();
        decimal CalculateTotal();
        string GenerateInvoice();
    }

    public class PhysicalProductOrder : IOrder
    {
        public string DeliveryAddress { get; set; }
        public string StorageLocation { get; set; }
        public string ProductStatus { get; set; }
        public decimal Price { get; set; }
        public decimal ShippingCost { get; set; }

        public void ProcessOrder()
        {
        }

        public decimal CalculateTotal()
        {
            return Price + ShippingCost;
        }

        public string GenerateInvoice()
        {
            return $"Invoice: Physical Product, Total: {CalculateTotal()}";
        }
    }

    public class DigitalProductOrder : IOrder
    {
        public string LicenseKey { get; set; }
        public string Format { get; set; }
        public DateTime ExpirationDate { get; set; }
        public decimal Price { get; set; }

        public void ProcessOrder()
        {
        }

        public decimal CalculateTotal()
        {
            return Price;
        }

        public string GenerateInvoice()
        {
            return $"Invoice: Digital Product, License: {LicenseKey}";
        }
    }

    public class SubscriptionOrder : IOrder
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string SubscriptionType { get; set; }
        public bool AutoRenewal { get; set; }
        public decimal MonthlyFee { get; set; }

        public void ProcessOrder()
        {
        }

        public decimal CalculateTotal()
        {
            int months = ((EndDate.Year - StartDate.Year) * 12) + EndDate.Month - StartDate.Month;
            return MonthlyFee * months;
        }

        public string GenerateInvoice()
        {
            return $"Invoice: Subscription, Type: {SubscriptionType}";
        }
    }

    public class ServiceOrder : IOrder
    {
        public DateTime ServiceDate { get; set; }
        public string ServiceStatus { get; set; }
        public string AdditionalTerms { get; set; }
        public decimal HourlyRate { get; set; }
        public int EstimatedHours { get; set; }

        public void ProcessOrder()
        {
        }

        public decimal CalculateTotal()
        {
            return HourlyRate * EstimatedHours;
        }

        public string GenerateInvoice()
        {
            return $"Invoice: Service, Date: {ServiceDate:d}";
        }
    }

    public class OrderFactory
    {
        public IOrder CreateOrder(string orderType)
        {
            return orderType.ToLower() switch
            {
                "physical" => new PhysicalProductOrder(),
                "digital" => new DigitalProductOrder(),
                "subscription" => new SubscriptionOrder(),
                "service" => new ServiceOrder(),
                _ => throw new ArgumentException($"Unknown order type: {orderType}")
            };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            OrderFactory factory = new OrderFactory();

            IOrder order1 = factory.CreateOrder("physical");
            var physicalOrder = order1 as PhysicalProductOrder;
            physicalOrder.DeliveryAddress = "123 Main St";
            physicalOrder.Price = 100m;
            physicalOrder.ShippingCost = 10m;
            order1.ProcessOrder();
            Console.WriteLine(order1.GenerateInvoice());

            IOrder order2 = factory.CreateOrder("digital");
            var digitalOrder = order2 as DigitalProductOrder;
            digitalOrder.LicenseKey = "ABC-123";
            digitalOrder.Price = 50m;
            order2.ProcessOrder();
            Console.WriteLine(order2.GenerateInvoice());

            IOrder order3 = factory.CreateOrder("subscription");
            var subscriptionOrder = order3 as SubscriptionOrder;
            subscriptionOrder.SubscriptionType = "Premium";
            subscriptionOrder.StartDate = DateTime.Now;
            subscriptionOrder.EndDate = DateTime.Now.AddMonths(6);
            subscriptionOrder.MonthlyFee = 20m;
            order3.ProcessOrder();
            Console.WriteLine(order3.GenerateInvoice());

            IOrder order4 = factory.CreateOrder("service");
            var serviceOrder = order4 as ServiceOrder;
            serviceOrder.ServiceDate = DateTime.Now;
            serviceOrder.HourlyRate = 50m;
            serviceOrder.EstimatedHours = 4;
            order4.ProcessOrder();
            Console.WriteLine(order4.GenerateInvoice());

            List<IOrder> allOrders = new List<IOrder> { order1, order2, order3, order4 };
            decimal totalRevenue = 0;
            foreach (var order in allOrders)
            {
                totalRevenue += order.CalculateTotal();
            }
            Console.WriteLine($"Total Revenue: {totalRevenue}");
        }
    }
}