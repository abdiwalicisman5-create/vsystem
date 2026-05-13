using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Stud.Data;
using Stud.Models;

namespace Stud.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _context;

        public RegisterModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Address { get; set; }

        [BindProperty]
        public DateTime Date { get; set; }

        [BindProperty]
        public string Department { get; set; }

        public IActionResult OnPost()
        {
            var info = new Info
            {
                Name = Name,
                Address = Address,
                Date = Date,
                Department = Department
            };

            _context.Info.Add(info);
            _context.SaveChanges();

            return RedirectToPage("/Students");
        }
    }
}