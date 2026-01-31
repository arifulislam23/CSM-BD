# CSM-BD


📚 BCS Book Catalog Solution

An ASP.NET Core MVC application built with .NET 8 following the N-Tier Architecture. This project allows users to manage a library catalog securely with features like authentication, search, sorting, and unit testing.

🏗️ Architecture Layers

The project is divided into five main layers to ensure separation of concerns and maintainability:

BCS.Entities: Contains core domain models (Book, User) and base entities.

BCS.DAL (Data Access Layer): Handles database interactions using EF Core and Repository Pattern.

BCS.BLL (Business Logic Layer): Contains service logic, DTOs, and business validations.

BCS.Web (UI Layer): ASP.NET Core MVC project with Razor views and Bootstrap 5 styling.

BCS.Tests: Unit tests for services using xUnit and Moq.

🚀 Features

Full CRUD: Create, Read, Update, and Delete books.

Authentication: Custom Cookie-based authentication with BCrypt password hashing.

Search & Filter: Find books by Title or Author.

Sorting: Sort books by Title or Published Year.

Soft Delete: Books are flagged as deleted without being removed from the database.

Audit Fields: Automatically tracks who created or updated a record and when.

Unit Testing: Services are fully tested using Mock repositories.

🛠️ Tech Stack

Framework: .NET 8 (ASP.NET Core MVC)

Database: SQLite (Entity Framework Core)

Mapping: AutoMapper

Security: BCrypt.Net

Testing: xUnit, Moq

Frontend: Bootstrap 5, Bootstrap Icons, SweetAlert2

⚙️ Setup Instructions (How to Run)

Follow these steps to get the application up and running on your local machine:

Prerequisites

Install .NET 8 SDK.

Install Visual Studio 2022 (or VS Code).

Steps to Run

Clone or Extract the project folder.

Open the Solution: Open BookCatalogSolution.sln in Visual Studio.

Restore Packages: Right-click on the Solution and select Restore NuGet Packages.

Database Initialization:

The application is configured to create the SQLite database automatically on the first run using dbContext.Database.EnsureCreated().

No manual migration is required.

Run the Project:

Set BCS.Web as the Startup Project.

Press F5 or click the Start button.

Run Tests (Optional):

Go to Test > Test Explorer.

Click Run All to verify service logic.

🔐 Test Credentials

By default, the system seeds an admin user during database creation. You can use these credentials to log in:

Username: admin

Password: admin123

Note: You can also create a new account using the Register page.

📂 Project Structure

BCS.Web/Controllers: Handles HTTP requests.

BCS.BLL/Services: Contains business rules and validation.

BCS.DAL/Repositories: Contains SQL/LINQ queries.

BCS.DAL/DbContext: SQLite configuration and Seed Data.

BCS.Tests/Services: Unit test cases for Book and User services.

using .NET 8