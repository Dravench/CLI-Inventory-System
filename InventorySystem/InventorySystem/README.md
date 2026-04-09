# CLI-Based Inventory Management System

A C# Console Application that implements a fully-featured **Inventory Management System** using Object-Oriented Programming principles.

---

## 📋 Features

| Feature | Status |
|---|---|
| Add / View Categories | ✅ |
| Add / View Suppliers | ✅ |
| Add / View / Search / Update / Delete Products | ✅ |
| Restock & Deduct Stock | ✅ |
| Transaction History | ✅ |
| Low Stock Report | ✅ |
| Total Inventory Value | ✅ |
| Login / Logout (Role-based) | ✅ |
| Input Validation & Exception Handling | ✅ |

---

## 🏗️ Project Structure

```
InventorySystem/
├── Models/
│   ├── Category.cs
│   ├── Supplier.cs
│   ├── Product.cs
│   ├── User.cs
│   └── TransactionRecord.cs
├── Services/
│   └── InventoryManager.cs
├── Program.cs
└── InventorySystem.csproj
```

---

## 🚀 How to Run

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download) installed

### Steps

```bash
# 1. Clone the repository
git clone https://github.com/YOUR_USERNAME/InventorySystem.git

# 2. Navigate to project folder
cd InventorySystem

# 3. Build and run
dotnet run
```

---

## 🔐 Default Login Credentials

| Username | Password | Role  |
|----------|----------|-------|
| admin    | admin123 | Admin |
| staff1   | staff123 | Staff |

---

## 🧱 OOP Concepts Used

- **Classes & Objects** — 5 model classes + 1 service class
- **Constructors** — All models use parameterized constructors
- **Properties** — Get/set with validation in backing fields
- **Encapsulation** — Private fields with controlled access via properties
- **Access Modifiers** — `public`, `private`, `private set`
- **Methods** — Business logic in `InventoryManager`
- **Exception Handling** — `try-catch` blocks with meaningful messages

---

## 📦 Models

| Model | Key Properties |
|---|---|
| `Category` | Id, Name, Description |
| `Supplier` | Id, Name, ContactPerson, Phone, Email |
| `Product` | Id, Name, CategoryId, SupplierId, Price, Quantity, LowStockThreshold |
| `User` | Id, Username, Password, Role |
| `TransactionRecord` | Id, ProductId, ProductName, Type, Quantity, Timestamp, Notes, PerformedBy |

---

## 📌 Notes

- Data is stored **in-memory** using `List<T>` — no database required.
- Sample seed data is loaded on startup for demo purposes.
- Low-stock items are highlighted in **red** in all product views.

---

*Built for academic purposes — OOP subject final project.*
