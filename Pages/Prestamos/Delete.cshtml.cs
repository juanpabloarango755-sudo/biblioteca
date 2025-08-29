using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace bibliotecaa.Pages.Prestamos
{
    public class DeleteModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public DeleteModel(BibliotecaContext context)
        {
            _context = context;
            Prestamo = new Prestamo();
        }
        [BindProperty]
        public Prestamo Prestamo { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (Prestamo == null)
                return NotFound();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo != null)
            {
                _context.Prestamos.Remove(prestamo);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
