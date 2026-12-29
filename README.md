# VelouraBeauty

## About the Project

VelouraBeauty is a web application for makeup products and makeup guides, developed using ASP.NET Core MVC. While developing this project, I aimed to apply my knowledge of web application development using C#, MVC architecture, Entity Framework Core, and SQL Server.

Through the application, users can view makeup products, add new products, update existing products, and delete them. Makeup guides can also be listed and managed.

## Project Objective

The main objective of this project is to develop a manageable web application with database connectivity and user interaction using fundamental web programming concepts.

During the development process, I improved my understanding of MVC architecture, data modeling, form handling, and database operations through practical implementation.

## Technologies Used

- **C#** – Server-side programming language
- **ASP.NET Core MVC (.NET 10)** – Web application framework
- **Entity Framework Core 10** – Database operations and ORM
- **SQL Server Express** – Database management and data storage
- **Razor** – Dynamic page rendering
- **HTML and CSS** – Page structure and styling
- **Bootstrap** – Responsive UI components
- **JavaScript** – Client-side interactions

## Application Features

### Makeup Products

- Adding, listing, viewing details, editing, and deleting products (CRUD)
- Managing product name, brand, color, product type, description, and price information
- Product image uploads
- Required field, length, and character validation for form inputs

### Makeup Guides

- Listing and viewing makeup guides
- Managing guide titles, descriptions, application steps, and image information
- Adding, editing, and deleting guide content

### Other Features

- Home page and promotional section
- About Us, information, and contact pages
- Responsive interface compatible with different screen sizes

## Project Structure

```text
VelouraBeauty/
├── Controllers/    # Controller classes handling incoming requests
├── Data/           # Entity Framework database context
├── Migrations/     # Database migration files
├── Models/         # Makeup product and guide models
├── ViewModels/     # Models used in views
├── Views/          # Razor views
├── wwwroot/        # CSS, JavaScript, and image files
└── Program.cs      # Application startup and service configuration
```

## Installation and Running

To run this project locally, the following tools must be installed:

- .NET 10 SDK
- SQL Server Express

### 1. Clone the Repository

```bash
git clone https://github.com/elf03/VelouraBeauty.git
cd VelouraBeauty/VelouraBeauty
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Install Entity Framework Core Tools

If the tool is not already installed:

```bash
dotnet tool install --global dotnet-ef
```

### 4. Create or Update the Database

```bash
dotnet ef database update
```

### 5. Run the Project

```bash
dotnet run
```

The application URL will be displayed in the terminal. Open this address in your browser to access the application.

### Database Connection

The database connection settings are located in the `appsettings.json` file. The current configuration uses the `SQLEXPRESS` instance of SQL Server Express.

If you are using a different SQL Server instance on your computer, you need to update the connection string accordingly.

## Security and Development Notes

As a Cybersecurity student, I also considered the importance of security controls during application development.

The project includes server-side validation for form inputs. Accepted file extensions are also restricted during image upload operations.

However, this project is intended for educational and development purposes and should not be considered a production-ready security implementation.

The current version does not include user authentication or role-based authorization. Therefore, management operations are accessible to everyone.

For a real-world deployment, authentication and authorization should be implemented. File uploads should include file size and actual file type validation. CSRF and other web security risks should also be reviewed.

Database connection details should not be exposed in source code and should instead be stored using secure configuration methods.

## What I Learned

While developing this project, I gained practical experience with:

- The fundamentals of MVC architecture and the Controller-Model-View relationship
- Database operations using Entity Framework Core
- Managing database migrations
- Form validation in ASP.NET Core
- File upload operations
- The importance of fundamental security controls in web applications

## Planned Improvements

- Implement user authentication and role-based authorization
- Improve product search and filtering functionality
- Add file size and content validation to image upload operations
- Make the contact form fully functional so that it can send messages
- Expand the application's security controls
