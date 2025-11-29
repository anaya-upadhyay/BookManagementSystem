# Book Management System - Project Structure

## Complete File Organization

```
BookManagementSystem/
│
├── 📁 Models/
│   └── Book.cs                          # Book entity with validation attributes
│
├── 📁 Data/
│   ├── BookDbContext.cs                 # EF Core DbContext
│   └── BookDbContextFactory.cs          # Design-time DbContext factory for migrations
│
├── 📁 Interfaces/
│   └── IBookService.cs                  # Service contract defining CRUD operations
│
├── 📁 Services/
│   └── BookService.cs                   # Implementation of IBookService
│
├── 📁 UI/
│   ├── ConsoleUI.cs                     # Console rendering with two-pane layout
│   └── BookManager.cs                   # UI coordinator integrating service with UI
│
├── 📁 Migrations/
│   ├── 20251129175219_InitialCreate.cs
│   ├── 20251129175219_InitialCreate.Designer.cs
│   └── BookDbContextModelSnapshot.cs
│
├── Program.cs                            # Application entry point with DI configuration
├── BookManagementSystem.csproj          # Project file with NuGet package references
│
├── 📄 README.md                         # Comprehensive documentation
├── 📄 QUICK_START.md                    # Quick reference guide
└── 📄 PROJECT_STRUCTURE.md              # This file
```

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                         Program.cs                          │
│                  (Entry Point + DI Setup)                   │
└──────────────────────────┬──────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────────┐
│                     UI Layer (UI/)                          │
│  ┌──────────────────┐         ┌──────────────────┐         │
│  │  BookManager.cs  │────────▶│  ConsoleUI.cs    │         │
│  │  (UI Controller) │         │  (Rendering)     │         │
│  └────────┬─────────┘         └──────────────────┘         │
└───────────┼─────────────────────────────────────────────────┘
            │ uses
            ▼
┌─────────────────────────────────────────────────────────────┐
│               Service Layer (Interfaces/ + Services/)       │
│  ┌──────────────────┐         ┌──────────────────┐         │
│  │ IBookService.cs  │◀────────│  BookService.cs  │         │
│  │   (Interface)    │         │ (Implementation) │         │
│  └──────────────────┘         └────────┬─────────┘         │
└─────────────────────────────────────────┼───────────────────┘
                                          │ uses
                                          ▼
┌─────────────────────────────────────────────────────────────┐
│                  Data Layer (Data/)                         │
│  ┌──────────────────┐         ┌──────────────────┐         │
│  │BookDbContext.cs  │────────▶│   SQLite DB      │         │
│  │  (EF Core)       │         │   (books.db)     │         │
│  └──────────────────┘         └──────────────────┘         │
│  ┌──────────────────────────────────────────────┐          │
│  │      BookDbContextFactory.cs                 │          │
│  │      (Design-time support)                   │          │
│  └──────────────────────────────────────────────┘          │
└─────────────────────────────────────────────────────────────┘
                           ▲
                           │ references
                           │
┌─────────────────────────────────────────────────────────────┐
│                    Model Layer (Models/)                    │
│                      ┌──────────────┐                       │
│                      │   Book.cs    │                       │
│                      │   (Entity)   │                       │
│                      └──────────────┘                       │
└─────────────────────────────────────────────────────────────┘
```

## Component Details

### 1. Models Layer
**Purpose**: Define domain entities
- **Book.cs**: Core entity with properties and validation attributes

### 2. Data Layer
**Purpose**: Database access and configuration
- **BookDbContext.cs**: EF Core context managing the Books DbSet
- **BookDbContextFactory.cs**: Enables design-time operations for migrations

### 3. Interfaces Layer
**Purpose**: Define service contracts
- **IBookService.cs**: Contract with 8 methods for CRUD + search operations

### 4. Services Layer
**Purpose**: Business logic implementation
- **BookService.cs**: Implements all business rules and database operations

### 5. UI Layer
**Purpose**: User interaction and display
- **ConsoleUI.cs**: Static utility class for rendering two-pane BIOS UI
- **BookManager.cs**: Orchestrates user input and service calls

### 6. Program.cs
**Purpose**: Application bootstrap
- Configures dependency injection container
- Registers DbContext with SQLite
- Registers services
- Ensures database creation
- Starts the application

## Design Patterns Used

### 1. Dependency Injection
```csharp
services.AddDbContext<BookDbContext>(...)
services.AddScoped<IBookService, BookService>()
services.AddScoped<BookManager>()
```

### 2. Repository Pattern
The `BookService` acts as a repository abstraction over EF Core

### 3. Service Layer Pattern
Business logic is separated from UI and data access

### 4. Factory Pattern
`BookDbContextFactory` creates DbContext instances for migrations

### 5. Interface Segregation
`IBookService` defines a clean contract for book operations

## Data Flow Example: Adding a Book

```
User Input (UI/BookManager.cs)
    │
    ├─ Collects: Title, Author, ISBN, etc.
    │
    ▼
BookManager.AddBookAsync()
    │
    ├─ Creates Book object
    │
    ▼
IBookService.AddBookAsync()
    │
    ├─ Implemented by BookService.cs
    │
    ▼
BookService.AddBookAsync()
    │
    ├─ Validates required fields
    ├─ Checks ISBN uniqueness
    │
    ▼
BookDbContext.Books.Add()
    │
    ▼
BookDbContext.SaveChangesAsync()
    │
    ▼
SQLite Database (books.db)
    │
    ▼
Returns: (Success: bool, Message: string)
    │
    ▼
UI displays result to user
```

## Technology Stack

| Layer | Technology |
|-------|------------|
| Framework | .NET 8 |
| Language | C# 12 |
| Database | SQLite |
| ORM | Entity Framework Core 8.0 |
| DI Container | Microsoft.Extensions.DependencyInjection |
| UI | Console (Box-drawing characters) |

## Key Features Implementation

| Feature | Location | Implementation |
|---------|----------|----------------|
| Two-Pane UI | `UI/ConsoleUI.cs` | Box-drawing chars, dual content areas |
| CRUD Operations | `Services/BookService.cs` | Async EF Core operations |
| ISBN Uniqueness | `Data/BookDbContext.cs` | Unique index constraint |
| Input Validation | `Services/BookService.cs` | Pre-save validation |
| Search | `Services/BookService.cs` | LINQ with Contains() |
| DI Setup | `Program.cs` | ServiceCollection configuration |
| Migrations | `Migrations/` | EF Core Code-First approach |

## Database Schema

### Books Table
```sql
CREATE TABLE Books (
    BookId INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Edition TEXT,
    AuthorName TEXT NOT NULL,
    PublisherName TEXT,
    ISBN TEXT NOT NULL UNIQUE,
    URL TEXT
);

CREATE UNIQUE INDEX IX_Books_ISBN ON Books (ISBN);
```

## NuGet Dependencies

```xml
Microsoft.EntityFrameworkCore (8.0.0)
Microsoft.EntityFrameworkCore.Sqlite (8.0.0)
Microsoft.EntityFrameworkCore.Design (8.0.0)
Microsoft.Extensions.DependencyInjection (8.0.0)
```

## Code Metrics

| Metric | Count |
|--------|-------|
| Total C# Files | 10 |
| Total Classes | 7 |
| Total Interfaces | 1 |
| Total Methods (approx) | 30+ |
| Lines of Code (approx) | 800+ |
| Migration Files | 3 |

## Coding Standards Applied

✓ XML documentation on public members
✓ Async/await for I/O operations
✓ Exception handling with user-friendly messages
✓ Nullable reference types enabled
✓ Descriptive variable names
✓ Single Responsibility Principle
✓ Interface-based design
✓ Proper namespace organization

## Build Output

```
BookManagementSystem/
├── bin/
│   └── Debug/
│       └── net8.0/
│           ├── BookManagementSystem.dll
│           ├── BookManagementSystem.exe
│           └── books.db (created at runtime)
└── obj/
    └── Debug/
        └── net8.0/
```

## Future Extensibility Points

1. **Add New Entity**: Create in `Models/`, extend `DbContext`
2. **Add New Service**: Create interface in `Interfaces/`, implement in `Services/`
3. **Change Database**: Modify connection string and provider in `Program.cs`
4. **Add Authentication**: Create new service, inject into `BookManager`
5. **Export/Import**: Add new methods to `IBookService`
6. **Add Logging**: Inject `ILogger<T>` into services

---

**Last Updated**: 2024
**Version**: 1.0
