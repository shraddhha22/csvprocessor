using CsvProcessor.Application.DTOs;
using CsvProcessor.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CsvProcessor.Web.Pages.Dashboard
{
    [Authorize]
    public class IndexModel : BasePageModel
    {
        private readonly IFileProcessingService _fileProcessingService;

        public IndexModel(IFileProcessingService fileProcessingService)
        {
            _fileProcessingService = fileProcessingService;
        }

        public IEnumerable<FileProcessingJobDto> Jobs { get; set; } = new List<FileProcessingJobDto>();

        [BindProperty]
        public string FilePath { get; set; } = string.Empty;

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (CurrentUserId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            // Read success message from TempData (set after Post-Redirect-Get)
            if (TempData["SuccessMessage"] is string successMsg)
            {
                SuccessMessage = successMsg;
            }

            Jobs = await _fileProcessingService.GetUserJobsAsync(CurrentUserId.Value);
            return Page();
        }

        public async Task<IActionResult> OnPostStartProcessingAsync()
        {
            if (CurrentUserId == null)
            {
                return RedirectToPage("/Account/Login");
            }

            if (string.IsNullOrWhiteSpace(FilePath))
            {
                ErrorMessage = "Please enter a valid file path";
                Jobs = await _fileProcessingService.GetUserJobsAsync(CurrentUserId.Value);
                return Page();
            }

            var result = await _fileProcessingService.StartProcessingAsync(
                CurrentUserId.Value,
                new FileProcessingRequestDto { FilePath = FilePath });

            if (result.Success)
            {
                // Use Post-Redirect-Get pattern to prevent form resubmission on refresh
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }
            else
            {
                ErrorMessage = result.Message;
            }

            Jobs = await _fileProcessingService.GetUserJobsAsync(CurrentUserId.Value);
            FilePath = string.Empty;
            return Page();
        }
    }
}
