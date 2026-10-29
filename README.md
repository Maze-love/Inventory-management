# 📦 Inventory Management System (IMS)

A web-based **Inventory Management System** built using **ASP.NET Core MVC**. This application provides a platform for managing products, categories, user accounts, and customer orders with role-specific views and controls.

---

## 🚀 Features

* **User Authentication & Role Management:** Secure login and account management handling different user types (Customers, Managers, and Administrators).


* **Product & Category Management:** Complete CRUD (Create, Read, Update, Delete) operations for managing inventory products and categories.


* **Order Processing & Management:** Customers can submit orders and view recent order history, while managers can oversee, track, edit, and update order statuses.


* **Entity Framework Core Integration:** Uses code-first migrations and `ApplicationDbContext` for reliable database handling.


* **Responsive Frontend:** Built with ASP.NET Core MVC Razor views (`.cshtml`), custom CSS, and JavaScript layouts.



---

## 🛠️ Tech Stack

* **Backend:** ASP.NET Core MVC (.NET)


* **Database ORM:** Entity Framework Core (with Migrations)


* **Frontend:** Razor Views, HTML5, CSS3, JavaScript


* **IDE / Tooling:** Visual Studio / .NET CLI



---

## 📂 Project Structure

```text
Inventory-management-main/
│
├── Actors/           # Role definitions and actor logic (Customer, Manager, Inventory)
├── Controllers/      # MVC Controllers handling routing and business logic
├── Data/             # Database context (ApplicationDbContext)
├── Migrations/       # EF Core database migration files
├── Models/           # Data models (Product, Category, Order, User, Login)
├── Properties/       # Launch settings and configuration
├── Views/            # Razor UI templates (Account, Customer, OrderManagement, ProductManager)
├── wwwroot/          # Static assets (CSS, JavaScript, Favicon)
├── Program.cs        # Application entry point and service configuration

```

---

## ⚙️ Getting Started

Follow these instructions to set up and run the project locally on your machine.

### Prerequisites

* [.NET SDK](https://dotnet.microsoft.com/download) installed on your system.
* An IDE like **Visual Studio** or **VS Code**.

### Installation & Running

1. **Clone or Download** the repository to your local machine.
2. Open a terminal and navigate to the project directory:
```bash
cd Inventory-management-main/Inventory-management-main

```


3. **Restore dependencies:**
```bash
dotnet restore

```


4. **Update the Database:** Apply the Entity Framework migrations to set up your database schema:
```bash
dotnet ef database update

```


5. **Run the Application:**
```bash
dotnet run

```


6. Open your web browser and navigate to the local URL provided in the terminal (typically `https://localhost:5001` or `http://localhost:5000`).

---

## 📄 Configuration

Database connection strings and application settings can be configured inside `appsettings.json` and `appsettings.Development.json`.
