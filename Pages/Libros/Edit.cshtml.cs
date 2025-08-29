using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace bibliotecaa.Pages.Libros
{
    public class EditModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public EditModel(BibliotecaContext context)
        {
            _context = context;
            Libro = new Libro();
        }
        [BindProperty]
        public Libro Libro { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Libro = await _context.Libros.FindAsync(id);
            if (Libro == null)
                return NotFound();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();
            _context.Attach(Libro).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
