# C# E-Commerce Order Management System
This project implements an E-Commerce Order Management System using C# collections.
It manages customers, orders, product categories, and order processing while maintaining status history.

---

## Features

* Add and manage customers
* Add, update, and remove orders
* Process orders using FIFO (Queue)
* Track order status using LIFO (Stack)
* Maintain unique product categories
* Display customers, orders, and categories

---

## Technologies Used

* C#
* .NET
* Collections (List, Dictionary, Queue, Stack, HashSet)

---

## Data Structures Used

* **List<Order>** → Stores all orders
* **Dictionary<int, Customer>** → Maps customer ID to customer details
* **HashSet<string>** → Stores unique product categories
* **Queue<Order>** → Processes orders (FIFO)
* **Stack<string>** → Tracks order status history (LIFO)

---

## Functionality Overview

### Customer Management

* Add customers using Dictionary
* Prevent duplicate customer IDs

### Order Management

* Add orders to list and queue
* Update order details
* Remove orders from system

### Order Processing

* Process orders in FIFO order using Queue

### Status Tracking

* Track all actions using Stack (LIFO)

### Categories

* Maintain unique product categories using HashSet

---

## Sample Output

Customer List:
ID: 1, Name: Alice, Email: [alice@example.com](mailto:alice@example.com)
ID: 2, Name: Bob, Email: [bob@example.com](mailto:bob@example.com)

Order List:
OrderID: 101, Product: Laptop, Price: 12000, CustomerID: 1
OrderID: 102, Product: Smartphone, Price: 850, CustomerID: 2

Product Categories:
Electronics
Fashion

Order Status History:
Order 103 removed
Order 102 processed
Order 101 processed
Order 102 updated
Order 103 added
Order 102 added
Order 101 added
Customer 2 added
Customer 1 added

---

## How to Run

1. Open the project in Visual Studio
2. Build the solution
3. Run the program (Ctrl + F5)

---

## Key Concepts

* C# Collections
* FIFO (Queue) and LIFO (Stack)
* Data management systems
* Real-world e-commerce workflow

---

## Limitations

* No validation for invalid inputs
* Removed orders are not removed from processing queue
* No persistence (data resets after program ends)
