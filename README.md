# Beverage Inventory Management System (Desktop)
A C#-based desktop application developed for managing beverage inventory, supplier relationships, and transaction history.

## 📊 Overview
Built during the 1st semester of my 3rd year (CS-311), this system provides a comprehensive suite for inventory control. It features a centralized dashboard and specialized modules for tracking stock levels, managing supplier data, and generating professional business reports.

## 🚀 Key Features
- **Inventory Tracking:** Full CRUD (Create, Read, Update, Delete) functionality for beverage products.
- **Supplier Management:** Maintain a detailed database of beverage providers and their contact information.
- **Transaction Logging:** Record and monitor all incoming and outgoing stock movements.
- **Reporting System:** Generate professional reports with support for PDF and Excel export.
- **Secure Authentication:** Integrated login system with account management capabilities.
- **Responsive Dashboard:** A modern UI for a bird's-eye view of current business metrics.

## 🛠 Tech Stack
- **Language:** C#
- **Framework:** .NET Framework 4.7.2
- **IDE:** Visual Studio
- **Database:** MySQL (MySql.Data integration)
- **Libraries:**
    - **iTextSharp**: For generating PDF reports.
    - **Microsoft.Office.Interop.Excel**: For Excel data export and reporting.
    - **BouncyCastle**: For cryptographic security functions.

## 📂 Project Structure
- `loginform.cs`: Main security entry point for the application.
- `dashboardform.cs`: The central hub for navigating the system's modules.
- `inventoryform.cs`: Interface for managing the product catalog.
- `suppliersform.cs`: Dedicated portal for vendor and supplier data.
- `transactionsform.cs`: Management tool for stock-in/stock-out history.
- `reportsform.cs`: Engine for generating business summaries and exports.
- `add/editForms`: Specialized dialogs for focused data entry and updates.

## 💻 Setup & Installation
1. Clone the repository to your local machine.
2. Open the `.sln` file in **Visual Studio**.
3. Ensure the required NuGet packages (`iTextSharp`, `MySql.Data`) are restored.
4. Configure your MySQL connection string in the `App.config` file.
5. Build and run the project using the **Start** button in Visual Studio.

---
*This documentation and portions of the code were assisted by **Gemini**.*
