using CsvProcessor.Application.DTOs;
using CsvProcessor.Domain.Entities;

namespace CsvProcessor.Application.Mappings
{
    public static class MappingExtensions
    {
        public static UserResponseDto ToDto(this User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };
        }

        public static FileProcessingJobDto ToDto(this FileProcessingJob job)
        {
            return new FileProcessingJobDto
            {
                Id = job.Id,
                FileName = job.FileName,
                FilePath = job.FilePath,
                Status = job.Status.ToString(),
                TotalRows = job.TotalRows,
                ProcessedRows = job.ProcessedRows,
                ErrorMessage = job.ErrorMessage,
                CreatedAt = job.CreatedAt,
                CompletedAt = job.CompletedAt
            };
        }

        public static CsvRecord ToEntity(this CsvRecordDto dto, int jobId, int rowNumber)
        {
            return new CsvRecord
            {
                FileProcessingJobId = jobId,
                RowNumber = rowNumber,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                City = dto.City,
                Country = dto.Country
            };
        }
    }
}
