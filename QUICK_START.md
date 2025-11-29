# Quick Start Guide

## Installation (3 Steps)

```bash
# 1. Navigate to project directory
cd BookManagementSystem

# 2. Restore packages
dotnet restore

# 3. Run the application
dotnet run
```

The database will be created automatically on first run!

## Quick Reference

### Navigation Keys
- **↑/↓** - Navigate menu
- **Enter** - Select/Confirm
- **ESC** - Exit/Cancel

### Main Menu Options

| Option | Description | Required Fields |
|--------|-------------|-----------------|
| 1. Add Book | Create new book | Title, Author, ISBN |
| 2. List All Books | View all books | None |
| 3. Search Books | Find by Title/ISBN | Search term |
| 4. Edit Book | Modify existing book | Book ID or ISBN |
| 5. Delete Book | Remove a book | Book ID or ISBN |
| 6. Exit | Close application | None |

### Sample Book Data for Testing

```
Title: The Pragmatic Programmer
Edition: 20th Anniversary Edition
Author: David Thomas, Andrew Hunt
Publisher: Addison-Wesley
ISBN: 978-0135957059
URL: https://pragprog.com/

Title: Clean Code
Edition: 1st Edition
Author: Robert C. Martin
Publisher: Prentice Hall
ISBN: 978-0132350884
URL: https://www.pearson.com/

Title: Design Patterns
Edition: 1st Edition
Author: Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides
Publisher: Addison-Wesley
ISBN: 978-0201633610
URL: https://www.oreilly.com/
```

## Common Commands

### Build Only
```bash
dotnet build
```

### Run Without Building
```bash
dotnet run --no-build
```

### Clean Build Artifacts
```bash
dotnet clean
```

### Database Management

#### Create Migration
```bash
dotnet ef migrations add MigrationName
```

#### Apply Migration
```bash
dotnet ef database update
```

#### Remove Last Migration
```bash
dotnet ef migrations remove
```

#### Reset Database
Delete `books.db` file and run the application again.

## File Locations

- **Database**: `books.db` (created in project root)
- **Executable**: `bin/Debug/net8.0/BookManagementSystem.dll`
- **Migrations**: `Migrations/` folder

## Troubleshooting

### Issue: Console characters display incorrectly
**Solution**: Use Windows Terminal, PowerShell 7+, or a Unicode-compatible terminal

### Issue: Database locked error
**Solution**: Close all instances of the application

### Issue: Build fails
**Solution**:
```bash
dotnet clean
dotnet restore
dotnet build
```

## Project Structure Overview

```
BookManagementSystem/
├── Models/              # Book entity
├── Data/                # Database context
├── Interfaces/          # Service contracts
├── Services/            # Business logic
├── UI/                  # Console UI
├── Migrations/          # EF Core migrations
└── Program.cs           # Entry point with DI
```

## Key Features

✓ BIOS-style two-pane UI
✓ Full CRUD operations
✓ SQLite database
✓ Entity Framework Core
✓ Dependency Injection
✓ Clean Architecture
✓ ISBN uniqueness validation
✓ Async/await pattern
✓ Input validation
✓ Search functionality

For detailed documentation, see [README.md](README.md)
