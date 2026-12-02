# TechNova - Malaz

## About the Project

Malaz is a web-based system that helps patients and their companions find hospitals with available beds and make reservation requests.

The main goal is to make finding available hospital beds easier and improve communication between patients and hospital staff.

## Main Features

- Search for hospitals with available beds.
- Filter beds by department and bed type.
- View hospital details and estimated arrival time.
- Temporarily reserve an available bed.
- Confirm reservations using OTP verification.
- Manage reservations and bed statuses through hospital reception.
- Manage hospitals and users through the admin dashboard.

## Technologies Used

- C#
- ASP.NET Core MVC
- SQL Server
- Entity Framework Core
- ASP.NET Core Identity
- SignalR for real-time updates (planned)

## Project Architecture

The project is organized into three main layers:

1. Presentation Layer (PL): Contains MVC Controllers, Views, and ViewModels.
2. Business Logic Layer (BLL): Contains services, business rules, and DTOs.
3. Data Access Layer (DAL): Contains entities, DbContext, configurations, and repositories.

## Repository Structure

- Malaz.BLL
- Malaz.DAL
- Malaz.PL
- Malaz.slnx
- README.md

## Team Collaboration

To keep the project organized and avoid conflicts, all team members should follow these rules:

1. Each member works on a separate branch.
2. Do not make changes directly to the main branch.
3. Commit changes with clear and meaningful messages.
4. Create a Pull Request when your task is completed.
5. Review changes before merging them into the main branch.
6. Avoid modifying another member's assigned files without coordination.

## Branch Naming

Use clear names for branches, such as:

- feature/authentication
- feature/patient-reservations
- feature/reception-management
- feature/admin-management
- feature/availability

Project status: Under development.

TechNova Team
