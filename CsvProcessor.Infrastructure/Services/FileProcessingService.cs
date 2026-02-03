using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using CsvProcessor.Application.DTOs;
using CsvProcessor.Application.Interfaces;
using CsvProcessor.Application.Mappings;
using CsvProcessor.Domain.Entities;
using CsvProcessor.Domain.Interfaces;
using CsvProcessor.Infrastructure.Data;
using CsvProcessor.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CsvProcessor.Infrastructure.Services
{
    public class FileProcessingService : IFileProcessingService
    {
        private readonly IFileProcessingJobRepository _jobRepository;
        private readonly ICsvRecordRepository _recordRepository;
        private readonly string _connectionString;

        public FileProcessingService(
            IFileProcessingJobRepository jobRepository,
            ICsvRecordRepository recordRepository,
            IConfiguration configuration)
        {
            _jobRepository = jobRepository;
            _recordRepository = recordRepository;
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not configured");
        }

        public async Task<ProcessingResultDto> StartProcessingAsync(int userId, FileProcessingRequestDto dto)
        {
            // Validate file exists
            if (!File.Exists(dto.FilePath))
            {
                return new ProcessingResultDto
                {
                    Success = false,
                    Message = "File not found at the specified path"
                };
            }

            // Check for duplicate job submission (prevent multiple jobs within 5 seconds)
            var existingJob = await _jobRepository.GetByUserIdAsync(userId);
            var recentJob = existingJob
                .Where(j => j.FilePath == dto.FilePath && j.Status == FileProcessingStatus.InProgress)
                .OrderByDescending(j => j.CreatedAt)
                .FirstOrDefault();

            if (recentJob != null)
            {
                var timeSinceCreation = DateTime.UtcNow - recentJob.CreatedAt;
                if (timeSinceCreation.TotalSeconds < 5)
                {
                    return new ProcessingResultDto
                    {
                        Success = false,
                        Message = "This file is already being processed. Please wait before submitting again."
                    };
                }
            }

            // Get total row count
            int totalRows = 0;
            using (var reader = new StreamReader(dto.FilePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                await csv.ReadAsync();
                csv.ReadHeader();
                while (await csv.ReadAsync())
                {
                    totalRows++;
                }
            }

            // Create job
            var job = new FileProcessingJob
            {
                UserId = userId,
                FilePath = dto.FilePath,
                FileName = Path.GetFileName(dto.FilePath),
                Status = FileProcessingStatus.InProgress,
                TotalRows = totalRows,
                ProcessedRows = 0,
                CurrentRowIndex = 0
            };

            await _jobRepository.AddAsync(job);
            await _jobRepository.SaveChangesAsync();

            // Start processing in background on thread pool
            var jobId = job.Id;
            Console.WriteLine($"[StartProcessing] Scheduling background task for job {jobId}");

            #pragma warning disable CS4014
            Task.Run(async () =>
            {
                Console.WriteLine($"[BackgroundTask] Task started for job {jobId}");
                await ProcessFileInBackgroundAsync(jobId);
                Console.WriteLine($"[BackgroundTask] Task finished for job {jobId}");
            });
            #pragma warning restore CS4014

            return new ProcessingResultDto
            {
                Success = true,
                Message = "File processing started",
                Job = job.ToDto()
            };
        }

        public async Task<IEnumerable<FileProcessingJobDto>> GetUserJobsAsync(int userId)
        {
            var jobs = await _jobRepository.GetByUserIdAsync(userId);
            return jobs.Select(j => j.ToDto());
        }

        public async Task<FileProcessingJobDto?> GetJobByIdAsync(int jobId)
        {
            var job = await _jobRepository.GetByIdAsync(jobId);
            return job?.ToDto();
        }

        private async Task ProcessFileInBackgroundAsync(int jobId)
        {
            Console.WriteLine($"[ProcessFileInBackground] Starting delay for job {jobId}");
            // Delay to ensure current request completes
            await Task.Delay(100);
            Console.WriteLine($"[ProcessFileInBackground] Delay complete for job {jobId}");

            try
            {
                Console.WriteLine($"[ProcessFileInBackground] Creating fresh DbContext for job {jobId}");
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseNpgsql(_connectionString)
                    .Options;

                using var dbContext = new ApplicationDbContext(options);
                var jobRepository = new FileProcessingJobRepository(dbContext);
                var recordRepository = new CsvRecordRepository(dbContext);

                Console.WriteLine($"[ProcessFileInBackground] Starting ProcessCsvFileAsync for job {jobId}");
                await ProcessCsvFileAsync(jobId, jobRepository, recordRepository).ConfigureAwait(false);
                Console.WriteLine($"[ProcessFileInBackground] Completed ProcessCsvFileAsync for job {jobId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ProcessFileInBackground] ERROR processing job {jobId}: {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine($"[ProcessFileInBackground] Stack trace: {ex.StackTrace}");
            }
        }

        public async Task ProcessCsvFileAsync(int jobId, IFileProcessingJobRepository jobRepository, ICsvRecordRepository recordRepository)
        {
            Console.WriteLine($"[ProcessCsvFileAsync] Starting for job {jobId}");
            var job = await jobRepository.GetByIdAsync(jobId);
            Console.WriteLine($"[ProcessCsvFileAsync] Got job {jobId}, FilePath: {job?.FilePath}");
            if (job == null)
            {
                Console.WriteLine($"[ProcessCsvFileAsync] Job {jobId} not found!");
                return;
            }

            try
            {
                Console.WriteLine($"[ProcessCsvFileAsync] Getting last processed row for job {jobId}");
                // Get last processed row for resume functionality
                int lastProcessedRow = await recordRepository.GetLastRowNumberByJobIdAsync(jobId);
                int currentRow = 0;
                Console.WriteLine($"[ProcessCsvFileAsync] Last processed row: {lastProcessedRow}");

                Console.WriteLine($"[ProcessCsvFileAsync] Creating CSV config");
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };

                Console.WriteLine($"[ProcessCsvFileAsync] Opening file: {job.FilePath}");
                using var reader = new StreamReader(job.FilePath);
                using var csv = new CsvReader(reader, config);

                Console.WriteLine($"[ProcessCsvFileAsync] Reading first line");
                csv.Read();
                csv.ReadHeader();
                Console.WriteLine($"[ProcessCsvFileAsync] Header read successfully");

                var records = new List<CsvRecord>();
                const int batchSize = 100;
                Console.WriteLine($"[ProcessCsvFileAsync] Starting to read CSV rows for job {jobId}");

                while (csv.Read())
                {
                    currentRow++;
                    Console.WriteLine($"[ProcessCsvFileAsync] Read row {currentRow} for job {jobId}");

                    // Skip already processed rows (for resume)
                    if (currentRow <= lastProcessedRow) continue;

                    var recordDto = new CsvRecordDto
                    {
                        FirstName = csv.GetField("FirstName") ?? string.Empty,
                        LastName = csv.GetField("LastName") ?? string.Empty,
                        Email = csv.GetField("Email") ?? string.Empty,
                        Phone = csv.GetField("Phone") ?? string.Empty,
                        Address = csv.GetField("Address") ?? string.Empty,
                        City = csv.GetField("City") ?? string.Empty,
                        Country = csv.GetField("Country") ?? string.Empty
                    };

                    records.Add(recordDto.ToEntity(jobId, currentRow));
                    Console.WriteLine($"[ProcessCsvFileAsync] Added record to batch, count: {records.Count}");

                    // Batch insert
                    if (records.Count >= batchSize)
                    {
                        Console.WriteLine($"[ProcessCsvFileAsync] Inserting batch of {records.Count} records for job {jobId}");
                        await recordRepository.AddRangeAsync(records);
                        await recordRepository.SaveChangesAsync();

                        job.ProcessedRows = currentRow;
                        job.CurrentRowIndex = currentRow;
                        jobRepository.Update(job);
                        await jobRepository.SaveChangesAsync();
                        Console.WriteLine($"[ProcessCsvFileAsync] Batch inserted and job updated, processed: {currentRow}");

                        records.Clear();
                    }
                }
                Console.WriteLine($"[ProcessCsvFileAsync] CSV reading loop finished, total rows: {currentRow}");

                // Insert remaining records
                if (records.Any())
                {
                    Console.WriteLine($"[ProcessCsvFileAsync] Inserting remaining {records.Count} records for job {jobId}");
                    await recordRepository.AddRangeAsync(records);
                    await recordRepository.SaveChangesAsync();
                    Console.WriteLine($"[ProcessCsvFileAsync] Remaining records inserted");
                }

                // Mark job as completed
                Console.WriteLine($"[ProcessCsvFileAsync] Marking job {jobId} as Completed");
                job.Status = FileProcessingStatus.Completed;
                job.ProcessedRows = job.TotalRows;
                job.CurrentRowIndex = job.TotalRows;
                job.CompletedAt = DateTime.UtcNow;
                jobRepository.Update(job);
                await jobRepository.SaveChangesAsync();
                Console.WriteLine($"[ProcessCsvFileAsync] Job {jobId} marked as Completed in database");
            }
            catch (Exception ex)
            {
                job.Status = FileProcessingStatus.Error;
                job.ErrorMessage = ex.Message;
                jobRepository.Update(job);
                await jobRepository.SaveChangesAsync();
            }
        }
    }
}
