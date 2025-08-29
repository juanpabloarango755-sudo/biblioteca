using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;

namespace bibliotecaa.Pages.Libros
{
    public class DeleteModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public DeleteModel(BibliotecaContext context)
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
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
