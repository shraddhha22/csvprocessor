# Complete Setup Instructions for CSV Processor Application

This document contains all the steps needed to get the CSV Processor Application running.

## Phase 1: System Setup (requires sudo)

### Step 1a: Add Microsoft Package Repository

```bash
wget https://packages.microsoft.com/config/ubuntu/$(lsb_release -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb
```

### Step 1b: Install .NET 6 SDK

```bash
sudo apt-get update
sudo apt-get install -y dotnet-sdk-6.0

# Verify installation
dotnet --version
```

### Step 1c: Install PostgreSQL

```bash
sudo apt-get install -y postgresql postgresql-contrib

# Start PostgreSQL service
sudo systemctl start postgresql
sudo systemctl enable postgresql

# Verify PostgreSQL is running
sudo systemctl status postgresql
```

### Step 1d: Configure PostgreSQL Database

```bash
# Launch PostgreSQL interactive terminal
sudo -u postgres psql
```

Inside the PostgreSQL prompt, copy and paste these commands:

```sql
-- Create a new user for the application
CREATE USER csvappuser WITH PASSWORD 'CsvApp@123';

-- Create the database
CREATE DATABASE csvprocessordb;

-- Grant privileges
GRANT ALL PRIVILEGES ON DATABASE csvprocessordb TO csvappuser;

-- Connect to the database
\c csvprocessordb

-- Grant schema privileges
GRANT ALL ON SCHEMA public TO csvappuser;

-- Exit psql
\q
```

## Phase 2-5: Application Code

**STATUS: ✓ COMPLETE** - All application code has been generated in the following structure:

```
CsvProcessorApp/
├── CsvProcessor.Domain/
│   ├── Entities/ (User.cs, FileProcessingJob.cs, CsvRecord.cs)
│   └── Interfaces/ (IRepository, IUserRepository, etc.)
├── CsvProcessor.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Mappings/
├── CsvProcessor.Infrastructure/
│   ├── Data/ (ApplicationDbContext.cs)
│   ├── Repositories/
│   ├── Services/ (PasswordHasher, AuthService, FileProcessingService)
│   └── DependencyInjection/
├── CsvProcessor.Web/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Pages/ (Account, Dashboard)
│   └── wwwroot/ (CSS, JS)
├── CsvProcessorApp.sln
├── sample_data.csv
└── README.md
```

## Phase 6: Build and Run Application

### Step 6a: Verify .NET Installation

```bash
cd /home/vedant-naidu/Documents/SHRADDHA/assignment/document-processor/CsvProcessorApp
dotnet --version
```

### Step 6b: Restore NuGet Packages

```bash
# Restore dependencies for all projects
dotnet restore
```

### Step 6c: Build the Solution

```bash
# Build the entire solution
dotnet build
```

### Step 6d: Apply Database Migrations

```bash
cd CsvProcessor.Web

# Install EF tools (if not already installed)
dotnet tool install --global dotnet-ef

# Add to PATH if needed
export PATH="$PATH:$HOME/.dotnet/tools"

# Create and apply migration
dotnet ef migrations add InitialCreate --project ../CsvProcessor.Infrastructure/CsvProcessor.Infrastructure.csproj
dotnet ef database update --project ../CsvProcessor.Infrastructure/CsvProcessor.Infrastructure.csproj
```

### Step 6e: Run the Application

```bash
# From the CsvProcessor.Web directory
dotnet run

# The application will start on:
# HTTPS: https://localhost:5001
# HTTP:  http://localhost:5000
```

## Phase 7: Test the Application

### Step 7a: Open in Browser

1. Open your web browser
2. Navigate to: `https://localhost:5001`

### Step 7b: Register Account

1. Click "Register"
2. Fill in the form:
   - First Name: Any name
   - Last Name: Any name
   - Email: your-email@example.com
   - Password: Any password (min 6 chars)
   - Confirm Password: Same password
3. Click "Register"

### Step 7c: Login

1. You'll be redirected to Dashboard automatically
2. Or click "Login" and enter your credentials

### Step 7d: Process a CSV File

1. You're now on the Dashboard
2. In the "Start File Processing" section, enter the file path:
   ```
   /home/vedant-naidu/Documents/SHRADDHA/assignment/document-processor/CsvProcessorApp/sample_data.csv
   ```
3. Click "Start Processing"
4. Watch the progress update in real-time
5. The file will be processed in batches of 100 records
6. When complete, the status will show "Completed"

## Troubleshooting Commands

### If .NET command not found:

```bash
# Check if .NET 6 is installed
dotnet --version

# If not found, reinstall:
sudo apt-get install -y dotnet-sdk-6.0
```

### If PostgreSQL connection fails:

```bash
# Check PostgreSQL status
sudo systemctl status postgresql

# Start PostgreSQL if not running
sudo systemctl start postgresql

# Check the connection string in appsettings.json
cat CsvProcessor.Web/appsettings.json | grep -A 1 "ConnectionStrings"
```

### If port 5000/5001 is already in use:

```bash
# Find the process using the port
sudo lsof -i :5000

# Kill the process
sudo kill -9 <PID>

# Or modify the port in launchSettings.json or use --urls parameter:
dotnet run --urls "https://localhost:5005;http://localhost:5004"
```

### If migration fails:

```bash
# Remove the existing migrations folder and try again
rm -rf CsvProcessor.Infrastructure/Migrations

# Recreate migration
dotnet ef migrations add InitialCreate --project ../CsvProcessor.Infrastructure/CsvProcessor.Infrastructure.csproj

# Apply it
dotnet ef database update --project ../CsvProcessor.Infrastructure/CsvProcessor.Infrastructure.csproj
```

### Clean rebuild if experiencing issues:

```bash
cd /home/vedant-naidu/Documents/SHRADDHA/assignment/document-processor/CsvProcessorApp

# Clean all build outputs
dotnet clean

# Restore packages
dotnet restore

# Rebuild
dotnet build

# Navigate to Web project
cd CsvProcessor.Web

# Run
dotnet run
```

## Project Configuration

The `appsettings.json` contains important configuration:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=csvprocessordb;Username=csvappuser;Password=CsvApp@123"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "CsvProcessorApp",
    "Audience": "CsvProcessorApp",
    "ExpiryHours": "24"
  }
}
```

⚠️ **For production:** Change the JWT Key to a more secure value!

## File Structure Overview

| Component | Purpose |
|-----------|---------|
| `CsvProcessor.Domain` | Business logic and entities |
| `CsvProcessor.Application` | DTOs, service interfaces, mappings |
| `CsvProcessor.Infrastructure` | Database, repositories, implementations |
| `CsvProcessor.Web` | Web UI (Razor Pages), controllers |
| `sample_data.csv` | Sample CSV file for testing |
| `Database/schema.sql` | Manual database schema (optional) |

## Key Features Implemented

✓ User Registration & Login with JWT authentication
✓ Clean Architecture with 4-layer design
✓ Repository Pattern for data access
✓ CSV file processing with batch inserts
✓ Progress tracking (In Progress, Completed, Error)
✓ Resume functionality for interrupted jobs
✓ Responsive Bootstrap UI
✓ Password hashing with PBKDF2
✓ Entity Framework Core with PostgreSQL
✓ Dependency Injection setup

## Next Steps

1. Follow the System Setup commands (Phase 1)
2. Run the Build and Run commands (Phase 6)
3. Test the application (Phase 7)
4. For production, update security settings in appsettings.json

## Support

For more details, refer to:
- `README.md` - Application overview and features
- `Database/schema.sql` - Database structure
- Source code files - Detailed implementations

**Good luck with your CSV Processor Application!** 🚀
