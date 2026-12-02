# Project Architecture

TechNova follows a Three-Tier Architecture.

## 1. Presentation Layer (PL)
- ASP.NET Core MVC
- Controllers
- Views
- ViewModels

## 2. Business Logic Layer (BLL)
- Services
- Business rules
- DTOs
- Service interfaces

## 3. Data Access Layer (DAL)
- Entities
- DbContext
- Entity configurations
- Repositories

## Main Technologies
- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity

## Important Notes
- Controllers should not contain business logic.
- Services handle business operations.
- DAL handles database access.
- ViewModels are used to transfer data between Controllers and Views.
