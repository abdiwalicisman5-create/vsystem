using Microsoft.AspNetCore.Mvc.RazorPages;
using Stud.Data;
using Stud.Models;

namespace Stud.Pages
{
    public class StudentsModel : PageModel
    {
        private readonly AppDbContext _context;

        public StudentsModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Info> Info { get; set; }

        public void OnGet()
        {
            Info = _context.Info.ToList();
        }
    }
}