# Warehouse Management System

A desktop application built with C# and Windows Forms to manage warehouse operations, including products, suppliers, stock-in transactions, stock-out transactions, and users.

The project is organized into separate business and data access layers to demonstrate structured application development and separation of responsibilities.

**Project Type:** Windows Desktop Application  
**Status:** Portfolio Project  
**Repository:** [WareHouse-System](https://github.com/mwageh690-cmyk/WareHouse-System)

## Overview

The Warehouse Management System is designed to organize common inventory operations through a desktop interface. It brings product and supplier management together with stock movement operations and user management.

The project demonstrates practical .NET development concepts, including Windows Forms, business logic separation, and data access organization.

## Features

### Product Management

- Add new products.
- Search for products.
- Update product information.
- Delete products.
- View product listings.

### Supplier Management

- Add new suppliers.
- Search for suppliers.
- Update supplier information.
- Delete suppliers.
- View supplier listings.

### Stock-In Operations

- Record product supply transactions.
- View recorded supply operations.

### Stock-Out Operations

- Record product issue transactions.
- View recorded issue operations.

### User Management

- Manage user records.
- Add, search for, update, and delete users.

### Login

- Provides a login form for accessing the application.

*Feature descriptions reflect the forms and modules present in the repository. Detailed permission rules and validation behavior should be documented after verification.*

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| Windows Forms | Desktop user interface |
| .NET Framework 4.7.2 | Application runtime |
| Visual Studio | Development environment |
| SQL Server | Database, if configured in the application environment |

## Architecture

The solution separates the application into three main responsibilities.

### Presentation Layer

Provides the Windows Forms interface through which users interact with the application.

Examples include product, supplier, login, stock-in, stock-out, and user management forms.

### Business Layer

**Project:** `WareHouseBussiness`

Contains the business operations used by the presentation layer and separates application logic from data access.

### Data Access Layer

**Project:** `WareHouseDataAccess`

Encapsulates database-related operations used by the business layer.

### Application Flow

```text
User
 |
 v
Presentation Layer
(Windows Forms)
 |
 v
Business Layer
(Business Operations)
 |
 v
Data Access Layer
(Data Operations)
 |
 v
Database
```

This organization helps separate user interface code, business rules, and persistence responsibilities.

## Project Structure

```text
WareHouse-System/
├── Global User/
├── Login/
├── Products/
├── StockIn/
├── StockOut/
├── Suppliers/
├── Users/
├── WareHouseBussiness/
├── WareHouseDataAccess/
├── Properties/
├── App.config
├── Form1.cs
├── Program.cs
├── WareHouse.csproj
├── WareHouse.sln
└── README.md
```

## Getting Started

### Prerequisites

- Windows
- Visual Studio with .NET desktop development support
- .NET Framework 4.7.2 targeting pack or compatible development tools
- SQL Server, if required by the configured data access layer

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/mwageh690-cmyk/WareHouse-System.git
   ```

2. Open `WareHouse.sln` in Visual Studio.

3. Restore any required NuGet packages, if applicable.

4. Review `App.config` and configure the database connection using your local environment settings.

5. Ensure that the required database and schema are available.

6. Set the `WareHouse` project as the startup project.

7. Build the solution and run the application.

> Database creation, schema import, and connection-string instructions should be added once the database setup files and configuration requirements have been verified.

## Database Design

The application manages products, suppliers, users, and stock movement operations.

Add the database ERD here when available:

`![Database ERD](docs/database-erd.png)`

Replace this placeholder with the actual ERD image and path before publishing the documentation.

## Screenshots

Screenshots of the application can be added here to demonstrate the user interface and major workflows.

Recommended screenshots:

- Login form
- Product management
- Supplier management
- Stock-in operations
- Stock-out operations
- User management

## Learning Objectives

This project provides practical experience with:

- C# desktop application development.
- Windows Forms event-driven programming.
- Separating business logic from data access.
- Organizing a multi-project .NET solution.
- Managing product, supplier, and inventory-related records.
- Implementing CRUD workflows in a desktop application.

## Future Improvements

Potential improvements include:

- Automated tests for business operations.
- More comprehensive input validation and error handling.
- Improved inventory reporting.
- Clear documentation of database relationships.
- Enhanced authorization and access control, if required.
- Improved maintainability and logging.

These are potential improvements, not claims about existing functionality.

## Author

**Mohamed Wageh**

- GitHub: [mwageh690-cmyk](https://github.com/mwageh690-cmyk)

## License

No license information is specified here. Add a license if you intend to distribute the project under explicit reuse terms.
