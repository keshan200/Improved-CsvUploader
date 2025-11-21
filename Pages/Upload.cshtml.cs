using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CsvUploaderApp.Data;
using CsvUploaderApp.Models;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace CsvUploaderApp.Pages
{
    public class UploadModel : PageModel
    {
        private readonly AppDbContext _context;

        public UploadModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public IFormFile? CsvFile { get; set; }

        [TempData] // TempData to store the success message
        public string? SuccessMessage { get; set; }
        
        [TempData] //store error msg
        public string? ErrorMessage { get; set; } 
        
        // List to display in the table
        public List<Person> People { get; set; } = new List<Person>();

        // GET method to fetch all records
        public async Task OnGetAsync()
        {
            People = await _context.People.ToListAsync<Person>();
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (CsvFile == null)
            {
                SuccessMessage = "No file selected.";
                return Page();
            }



            if (!CsvFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = "Only CSV files are allowed.";
                return Page();
            }

            using var stream = CsvFile.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                HeaderValidated = null,
                MissingFieldFound = null
            });

            var records = csv.GetRecords<Person>().ToList();
            _context.People.AddRange(records);
            await _context.SaveChangesAsync();

            SuccessMessage = $"{records.Count} records successfully uploaded!";
            return RedirectToPage(); // Redirect to clear the form
        }
    
    }
}
