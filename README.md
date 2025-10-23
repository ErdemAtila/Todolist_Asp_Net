# Groups MVC Application

A clean architecture ASP.NET Core MVC application for managing groups with Entity Framework Core and SQLite database.

## 🏗️ Architecture

This project follows a **3-layer clean architecture**:

- **MVC Layer** - Presentation layer with controllers and views
- **APP Layer** - Business logic layer with services and domain models
- **CORE Layer** - Infrastructure layer with base classes and interfaces

## 🚀 Features

- **Full CRUD Operations** for Groups management
- **Entity Framework Core** with SQLite database
- **Clean Architecture** with separation of concerns
- **Bootstrap UI** with responsive design
- **Font Awesome Icons** integration
- **Data Validation** with client and server-side validation
- **Welcome Page** with application overview

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [JetBrains Rider](https://www.jetbrains.com/rider/) or [VS Code](https://code.visualstudio.com/)

## 🛠️ Setup Instructions

### 1. Clone the Repository
```bash
git clone https://github.com/ErdemAtila/groups_mvc.git
cd groups_mvc
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Build the Solution
```bash
dotnet build
```

### 4. Run Database Migrations
```bash
cd MVC
dotnet ef database update
```

### 5. Run the Application
```bash
dotnet run
```

The application will be available at: `https://localhost:5243` or `http://localhost:5243`

## 📁 Project Structure

```
GroupsMVC/
├── MVC/                    # Presentation Layer
│   ├── Controllers/        # MVC Controllers
│   ├── Views/             # Razor Views
│   ├── Models/            # View Models
│   └── wwwroot/          # Static files
├── APP/                   # Business Logic Layer
│   ├── Domain/           # Domain Entities
│   ├── Models/           # Request/Response Models
│   ├── Services/         # Business Services
│   └── Migrations/       # Database Migrations
└── CORE/                 # Infrastructure Layer
    └── APP/              # Base classes and interfaces
```

## 🗄️ Database

The application uses **SQLite** database with the following structure:

- **Groups Table**: Stores group information (Id, Name, Description, Guid)

## 🎯 Usage

1. **View Groups**: Navigate to `/Groups` to see all groups
2. **Create Group**: Click "Create New" to add a new group
3. **Edit Group**: Click "Edit" on any group to modify it
4. **Delete Group**: Click "Delete" to remove a group
5. **View Details**: Click "Details" to see group information

## 🔧 Development

### Adding New Features

1. **Domain Entity**: Add to `APP/Domain/`
2. **Models**: Add Request/Response models to `APP/Models/`
3. **Service**: Implement business logic in `APP/Services/`
4. **Controller**: Add MVC controller in `MVC/Controllers/`
5. **Views**: Create Razor views in `MVC/Views/`
6. **Migration**: Create database migration with `dotnet ef migrations add <name>`

### Database Migrations

```bash
# Add new migration
dotnet ef migrations add <MigrationName>

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

## 🧪 Testing

The application includes:
- **Client-side validation** with jQuery
- **Server-side validation** with data annotations
- **Business logic validation** in services

## 📝 License

This project is created for educational purposes.

## 👨‍💻 Author

**Erdem Atila**
- GitHub: [@ErdemAtila](https://github.com/ErdemAtila)

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

---

**Happy Coding! 🎉**
