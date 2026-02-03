# CSV Processor Application

A .NET 6 web application that processes CSV files and stores data in PostgreSQL database.

## Technology Stack

- **Framework:** .NET 6
- **UI:** Razor Pages (MVC)
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Authentication:** Custom JWT
- **Architecture:** Clean Architecture
- **Pattern:** Repository Pattern
- **DI Container:** Unity Container

## Project Structure

```
CsvProcessorApp/
├── CsvProcessor.Domain/          # Domain entities and interfaces
├── CsvProcessor.Application/     # Application services and DTOs
├── CsvProcessor.Infrastructure/  # Data access and external services
├── CsvProcessor.Web/             # Web application (Razor Pages)
├── README.md
└── sample_data.csv
```

## Features

- User Registration and Login
- JWT-based Authentication
- CSV File Processing
- Progress Tracking
- Resume after Crash (tracks current row index)
- Dashboard with file status (In Progress, Completed, Error)
- Batch processing for efficient database inserts

## CSV Structure

The application expects CSV files with the following columns:

```
FirstName, LastName, Email, Phone, Address, City, Country
```

## Setup Instructions

### Prerequisites

1. .NET 6 SDK
2. PostgreSQL 12+

### Step 1: Install Dependencies (with sudo)

```bash
# Add Microsoft package repository
wget https://packages.microsoft.com/config/ubuntu/$(lsb_release -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Install .NET 6 SDK
sudo apt-get update
sudo apt-get install -y dotnet-sdk-6.0

# Install PostgreSQL
sudo apt-get install -y postgresql postgresql-contrib

# Start PostgreSQL service
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

### Step 2: Configure PostgreSQL Database

```bash
# Connect to PostgreSQL
sudo -u postgres psql

# Run these SQL commands:
CREATE USER csvappuser WITH PASSWORD 'CsvApp@123';
CREATE DATABASE csvprocessordb;
GRANT ALL PRIVILEGES ON DATABASE csvprocessordb TO csvappuser;
\c csvprocessordb
GRANT ALL ON SCHEMA public TO csvappuser;
\q
```

### Step 3: Build and Run the Application

```bash
cd CsvProcessorApp

# Restore NuGet packages
dotnet restore

# Build the solution
dotnet build

# Apply database migrations
cd CsvProcessor.Web
dotnet ef database update

# Run the web application
dotnet run
```

The application will be available at:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`

## Usage

1. Open your browser and navigate to the application URL
2. Click "Register" to create a new account
3. Login with your credentials
4. Go to Dashboard
5. Enter the file path to your CSV file (e.g., `/home/vedant-naidu/Documents/SHRADDHA/assignment/document-processor/CsvProcessorApp/sample_data.csv`)
6. Click "Start Processing"
7. Monitor the progress in real-time

## Design Patterns Used

1. **Repository Pattern:** Abstracts data access logic
2. **Clean Architecture:** Separates concerns into layers
   - Domain: Business logic and entities
   - Application: DTOs and service interfaces
   - Infrastructure: Implementations and database access
   - Web: UI and HTTP handling
3. **Dependency Injection:** Using Unity Container and built-in DI

## API Endpoints (Razor Pages)

- `GET /` - Home page
- `GET /Account/Register` - Registration page
- `POST /Account/Register` - Register new user
- `GET /Account/Login` - Login page
- `POST /Account/Login` - Authenticate user
- `GET /Account/Logout` - Logout
- `GET /Dashboard` - Dashboard (requires authentication)
- `POST /Dashboard?handler=StartProcessing` - Start file processing

## Database Schema

### Users Table
- Id (Primary Key)
- FirstName, LastName
- Email (Unique)
- PasswordHash
- CreatedAt

### FileProcessingJobs Table
- Id (Primary Key)
- UserId (Foreign Key)
- FilePath, FileName
- Status (InProgress, Completed, Error)
- TotalRows, ProcessedRows, CurrentRowIndex
- ErrorMessage
- CreatedAt, CompletedAt

### CsvRecords Table
- Id (Primary Key)
- FileProcessingJobId (Foreign Key)
- RowNumber
- FirstName, LastName, Email, Phone, Address, City, Country
- CreatedAt

## Configuration

Update `CsvProcessor.Web/appsettings.json`:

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

## Troubleshooting

### PostgreSQL Connection Issues

```bash
# Check if PostgreSQL is running
sudo systemctl status postgresql

# Restart PostgreSQL
sudo systemctl restart postgresql

# View PostgreSQL logs
sudo tail -f /var/log/postgresql/postgresql-*-main.log
```

### .NET Build Errors

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Migration Errors

```bash
# Install EF tools
dotnet tool install --global dotnet-ef

# Create new migration
dotnet ef migrations add InitialCreate --project ../CsvProcessor.Infrastructure/CsvProcessor.Infrastructure.csproj

# Apply migration
dotnet ef database update --project ../CsvProcessor.Infrastructure/CsvProcessor.Infrastructure.csproj
```

### Port Already in Use

```bash
# Find and kill process using port 5000/5001
sudo lsof -i :5000
sudo kill -9 <PID>
```

## Performance Optimizations

- Batch inserts of 100 records at a time
- Asynchronous database operations
- Resume functionality for interrupted processing
- Indexed queries on foreign keys

## Security Features

- PBKDF2 password hashing with SHA256
- JWT token-based authentication
- HttpOnly and Secure cookie flags
- SameSite cookie protection
- Database user with limited privileges

## Author

Generated as part of CSV Processor Assignment

## License

MIT License
