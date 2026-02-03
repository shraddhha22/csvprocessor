-- Create User for Application
CREATE USER csvappuser WITH PASSWORD 'CsvApp@123';

-- Create Database
CREATE DATABASE csvprocessordb;

-- Grant Privileges
GRANT ALL PRIVILEGES ON DATABASE csvprocessordb TO csvappuser;

-- Connect to database
\c csvprocessordb

-- Grant schema privileges
GRANT ALL ON SCHEMA public TO csvappuser;

-- Users Table
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" SERIAL PRIMARY KEY,
    "FirstName" VARCHAR(100) NOT NULL,
    "LastName" VARCHAR(100) NOT NULL,
    "Email" VARCHAR(256) NOT NULL UNIQUE,
    "PasswordHash" TEXT NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- FileProcessingJobs Table
CREATE TABLE IF NOT EXISTS "FileProcessingJobs" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" INTEGER NOT NULL REFERENCES "Users"("Id") ON DELETE CASCADE,
    "FilePath" VARCHAR(500) NOT NULL,
    "FileName" VARCHAR(256) NOT NULL,
    "Status" INTEGER NOT NULL DEFAULT 0,
    "TotalRows" INTEGER NOT NULL DEFAULT 0,
    "ProcessedRows" INTEGER NOT NULL DEFAULT 0,
    "CurrentRowIndex" INTEGER NOT NULL DEFAULT 0,
    "ErrorMessage" TEXT,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    "CompletedAt" TIMESTAMP WITH TIME ZONE
);

-- CsvRecords Table
CREATE TABLE IF NOT EXISTS "CsvRecords" (
    "Id" SERIAL PRIMARY KEY,
    "FileProcessingJobId" INTEGER NOT NULL REFERENCES "FileProcessingJobs"("Id") ON DELETE CASCADE,
    "RowNumber" INTEGER NOT NULL,
    "FirstName" VARCHAR(100),
    "LastName" VARCHAR(100),
    "Email" VARCHAR(256),
    "Phone" VARCHAR(50),
    "Address" VARCHAR(500),
    "City" VARCHAR(100),
    "Country" VARCHAR(100),
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Create indexes for faster queries
CREATE INDEX IF NOT EXISTS "IX_CsvRecords_FileProcessingJobId" ON "CsvRecords"("FileProcessingJobId");
CREATE INDEX IF NOT EXISTS "IX_FileProcessingJobs_UserId" ON "FileProcessingJobs"("UserId");
CREATE INDEX IF NOT EXISTS "IX_Users_Email" ON "Users"("Email");
