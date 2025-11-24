# CaughtOnJob

A modern job board platform built with ASP.NET Core that connects job seekers with companies.

## Features

* Dual User Types: Separate portals for job seekers and companies
* Company Profiles with logos, culture, and benefits
* Job Listings: Post and manage opportunities
* User Authentication with ASP.NET Identity
* Role-Based Access: Admin, Company, JobSeeker
* Responsive Design with modern dark theme

## Tech Stack

**Backend:** ASP.NET Core 8.0 (C#)
**Frontend:** Razor Pages, JavaScript, CSS
**Database:** SQL Server with Entity Framework Core
**Authentication:** ASP.NET Identity
**ORM:** Entity Framework Core

## Prerequisites

* .NET 8.0 SDK
* SQL Server (LocalDB, Express, or full version)
* JetBrains Rider or Visual Studio 2022
* Git

## Local Development Setup

### 1. Clone the Repository

```bash
git clone https://github.com/drkcutie/CaughtOnJob.git
cd CaughtOnJob
```

### 2. Install Dependencies

```bash
dotnet restore
```

### 3. Configure Database Connection

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CaughtOnJobDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

**Connection String Options:**

* **LocalDB (Windows):** `Server=(localdb)\\mssqllocaldb;Database=CaughtOnJobDb;Trusted_Connection=true;`
* **SQL Express:** `Server=localhost\\SQLEXPRESS;Database=CaughtOnJobDb;Trusted_Connection=true;`
* **SQL Server with Auth:** `Server=localhost;Database=CaughtOnJobDb;User Id=sa;Password=YourPassword;TrustServerCertificate=true;`

### 4. Set Up the Database

#### Option A: Using EF Core CLI (Recommended)

```bash
dotnet tool install --global dotnet-ef

dotnet ef migrations add InitialCreate

dotnet ef database update
```

#### Option B: Using db.sh (macOS/Linux)

```bash
chmod +x db.sh
./db.sh add InitialCreate
./db.sh update
```

#### Option C: Using PowerShell (Windows)

```powershell
.\db.ps1 add InitialCreate
.\db.ps1 update
```

### 5. Seed Default Roles

The application automatically seeds the following roles on startup:

* Admin
* Company
* JobSeeker

### 6. Run the Application

```bash
dotnet run
```

The application will be available at:

* HTTPS: [https://localhost:7001](https://localhost:7001)
* HTTP: [http://localhost:5000](http://localhost:5000)

## Database Management Scripts

| Command              | Description                |
| -------------------- | -------------------------- |
| `./db.sh add <name>` | Create a new migration     |
| `./db.sh update`     | Apply migrations           |
| `./db.sh remove`     | Remove last migration      |
| `./db.sh drop`       | Drop the database          |
| `./db.sh reset`      | Drop and recreate database |
| `./db.sh list`       | List all migrations        |

### Examples

```bash
./db.sh add AddJobSeekerProfile
./db.sh update
./db.sh reset
./db.sh list
```

## Database Schema

**Core Tables:**

* AspNetUsers: User authentication and identity
* AspNetRoles: User roles (Admin, Company, JobSeeker)
* Companies: Company profiles and information
* JobSeekers: Job seeker profiles
* Jobs: Job listings
* Applications: Job applications

**Company Profile Fields:**

* Basic Info: Name, Industry, Size, Founded Year
* Description: Company overview, culture, benefits
* Contact: Person, Email, Phone
* Location: Address, City, State, Country, ZIP
* Online: Website, LinkedIn
* Branding: Logo upload

## User Roles & Access

**JobSeeker:**

* Create and manage profile
* Browse and search jobs
* Apply to jobs
* Track applications
* View company profiles

**Company:**

* Create and manage company profile
* Post job listings
* Review applications
* Manage posted jobs
* Upload company logo

**Admin:**

* Full system access
* User management
* Content moderation
* System configuration

## Features in Detail

**Registration & Authentication:**

* Email/username-based registration
* Password validation (minimum 6 characters)
* Role-based redirect after login
* Session management
* Secure logout

**Company Profile Creation:**

* Required fields: Company Name, Contact Person, Email, Phone
* Optional fields: Industry, Size, Description, Culture, Benefits
* Location information
* Social media links (Website, LinkedIn)
* Logo upload (JPG, PNG, SVG, max 2MB)

**File Uploads:**

* Company logos stored in `wwwroot/uploads/logos/`
* Supported formats: JPG, JPEG, PNG, SVG
* Automatic filename sanitization
* File size validation

## Deployment

See the deployment guide for options including:

* Azure App Service (Recommended for ASP.NET + SQL Server)
* Railway
* Render
* DigitalOcean

## Security Features

* ASP.NET Identity for authentication
* Password hashing and validation
* Anti-forgery tokens on forms
* Role-based authorization
* Session management
* SQL injection prevention (EF Core parameterization)

## Troubleshooting

**Database Connection Issues:**

```bash
dotnet ef database update --verbose
./db.sh reset
```

**Migration Conflicts:**

```bash
./db.sh remove
./db.sh add NewMigrationName
./db.sh update
```

**Port Already in Use:**
Edit `Properties/launchSettings.json` to change ports:

```json
{
  "applicationUrl": "https://localhost:7002;http://localhost:5001"
}
```

## Project Structure

```
CaughtOnJob/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── CompanyController.cs
│   ├── JobSeekerController.cs
│   └── DashboardController.cs
├── Models/              # Data models
│   ├── ApplicationUser.cs
│   ├── Company.cs
│   ├── JobSeeker.cs
│   └── Job.cs
├── Views/               # Razor views
│   ├── Account/
│   ├── Company/
│   ├── JobSeeker/
│   └── Shared/
├── Data/                # Database context
│   └── ApplicationDbContext.cs
├── wwwroot/             # Static files
│   ├── css/
│   ├── js/
│   └── uploads/
├── Migrations/          # EF Core migrations
├── db.sh               # Database management script
└── appsettings.json    # Configuration
```

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Author

[drkcutie - GitHub](https://github.com/drkcutie)

## Support

* Open an issue on GitHub Issues
* Check existing documentation
* Review closed issues for solutions

Made with ASP.NET Core
