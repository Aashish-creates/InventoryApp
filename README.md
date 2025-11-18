📦 Inventory Management System

A full-stack Inventory App built using Angular, ASP.NET Core Web API, and SQL Server

🚀 Overview

This project is a complete Inventory Management System designed to handle real-world workflows including products, purchases, sales, billing, and customer reports.
It features clean API integration, database-driven logic (stored procedures), and a responsive Angular frontend.

🛠️ Tech Stack
Frontend:

Angular

TypeScript

Bootstrap

Backend:

ASP.NET Core Web API

ADO.NET (SQL Server)

RESTful architecture

Database:

SQL Server

Stored Procedures

Joins, Views, Transactions

📌 Features
🔹 Inventory

Add / Update / Delete products

Real-time stock updates

Reorder level tracking

🔹 Purchases

Add purchase entries

Automatically increase stock

Transaction-based updates

🔹 Sales

Add sales entries

Automatically decrease stock

Sale validation when stock is low

🔹 Billing

Save bill details

Customer-wise billing summary

🔹 Customer Reports

Complete customer → purchase → sales → billing → inventory tracking

Consolidated reporting APIs

📡 API Endpoints

All endpoints built using ASP.NET Core Web API + ADO.NET.

Example Modules

/api/inventory

/api/purchase

/api/sale

/api/bill

/api/customerReport

Full CRUD and GET/POST endpoints implemented with SQL stored procedures.

🗄️ Database

SQL Server schema includes tables such as:

Inventory

Purchase

Sales

Customer

Bill

Every operation is handled through stored procedures for better performance & security.

Examples include:

SP_AddPurchase

SP_AddSale

sp_GetCustomerFullDetails

sp_SaveBillDetails

📷 Screenshots (Optional)

Add UI screenshots here if you want (Inventory, Purchase, Sales pages).

▶️ Running the Project
Backend (ASP.NET Core)

Open the solution in Visual Studio

Update appsettings.json with your SQL connection string

Run the API project

Frontend (Angular)
npm install
ng serve -o


Backend must be running before using the frontend.

🧩 Folder Structure
Inventory-App/
 ├── frontend/ (Angular app)
 ├── backend/ (ASP.NET Core API)
 └── database/ (SQL scripts & stored procedures)

🎯 Purpose

This project was built to practice and improve:

Full-stack development

API design with ASP.NET Core

SQL stored procedures

Frontend–backend integration

Inventory & billing workflows

🤝 Contributions

Pull requests and suggestions are welcome!

📬 Contact

If you'd like help or have suggestions, feel free to open an issue or contact me.
