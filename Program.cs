using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineStoreOrderSystem
{
    // Order class
    class Order
    {
        public int OrderId { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public int CustomerId { get; set; }
    }

    // Customer class
    class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    // Order Management System
    class OrderSystem
    {
        private List<Order> orders = new List<Order>();
        private Dictionary<int, Customer> customers = new Dictionary<int, Customer>();
        private HashSet<string> productCategories = new HashSet<string>();
        private Queue<Order> processingQueue = new Queue<Order>();
        private Stack<string> statusHistory = new Stack<string>();

        // Add customer
        public void AddCustomer(Customer customer)
        {
            if (!customers.ContainsKey(customer.CustomerId))
            {
                customers[customer.CustomerId] = customer;
                statusHistory.Push($"Customer {customer.CustomerId} added");
            }
        }

        // Add new order
        public void AddOrder(Order order, string category)
        {
            orders.Add(order);
            processingQueue.Enqueue(order);
            productCategories.Add(category);
            statusHistory.Push($"Order {order.OrderId} added");
        }

        // Update order
        public void UpdateOrder(int orderId, string newProductName, double newPrice)
        {
            var order = orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order != null)
            {
                order.ProductName = newProductName;
                order.Price = newPrice;
                statusHistory.Push($"Order {orderId} updated");
            }
        }

        // Remove order
        public void RemoveOrder(int orderId)
        {
            var order = orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order != null)
            {
                orders.Remove(order);
                statusHistory.Push($"Order {orderId} removed");
            }
        }

        // Process next order (FIFO)
        public void ProcessNextOrder()
        {
            if (processingQueue.Count > 0)
            {
                var order = processingQueue.Dequeue();
                statusHistory.Push($"Order {order.OrderId} processed");
            }
        }

        // Show status history (LIFO)
        public void ShowStatusHistory()
        {
            Console.WriteLine("Order Status History:");
            foreach (var status in statusHistory)
            {
                Console.WriteLine(status);
            }
        }

        // Show all customers
        public void ShowCustomers()
        {
            Console.WriteLine("Customer List:");
            foreach (var customer in customers.Values)
            {
                Console.WriteLine($"ID: {customer.CustomerId}, Name: {customer.Name}, Email: {customer.Email}");
            }
        }

        // Show all orders
        public void ShowOrders()
        {
            Console.WriteLine("Order List:");
            foreach (var order in orders)
            {
                Console.WriteLine($"OrderID: {order.OrderId}, Product: {order.ProductName}, Price: {order.Price}, CustomerID: {order.CustomerId}");
            }
        }

        // Show product categories
        public void ShowCategories()
        {
            Console.WriteLine("Product Categories:");
            foreach (var category in productCategories)
            {
                Console.WriteLine(category);
            }
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            OrderSystem system = new OrderSystem();

            // Add customers
            system.AddCustomer(new Customer { CustomerId = 1, Name = "Alice", Email = "alice@example.com" });
            system.AddCustomer(new Customer { CustomerId = 2, Name = "Bob", Email = "bob@example.com" });

            // Add orders
            system.AddOrder(new Order { OrderId = 101, ProductName = "Laptop", Price = 12000, CustomerId = 1 }, "Electronics");
            system.AddOrder(new Order { OrderId = 102, ProductName = "Phone", Price = 8000, CustomerId = 2 }, "Electronics");
            system.AddOrder(new Order { OrderId = 103, ProductName = "Shoes", Price = 500, CustomerId = 1 }, "Fashion");

            // Update an order
            system.UpdateOrder(102, "Smartphone", 850);

            // Process orders
            system.ProcessNextOrder();
            system.ProcessNextOrder();

            // Remove an order
            system.RemoveOrder(103);

            // Display data
            system.ShowCustomers();
            system.ShowOrders();
            system.ShowCategories();
            system.ShowStatusHistory();
        }
    }
}
