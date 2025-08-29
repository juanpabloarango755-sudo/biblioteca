using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace bibliotecaa.Pages.Prestamos
{
    public class EditModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public EditModel(BibliotecaContext context)
        {
            _context = context;
            Prestamo = new Prestamo();
            Libros = new SelectList(Enumerable.Empty<Libro>(), "Id", "Titulo");
            Usuarios = new SelectList(Enumerable.Empty<Usuario>(), "Id", "Nombre");
            PrestamosExistentes = new List<Prestamo>();
        }
        [BindProperty]
        public Prestamo Prestamo { get; set; }
        public SelectList Libros { get; set; }
        public SelectList Usuarios { get; set; }
        public List<Prestamo> PrestamosExistentes { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Prestamo = await _context.Prestamos.FindAsync(id);
            if (Prestamo == null)
                return NotFound();
            Libros = new SelectList(_context.Libros.ToList(), "Id", "Titulo");
            Usuarios = new SelectList(_context.Usuarios.ToList(), "Id", "Nombre");
            PrestamosExistentes = await _context.Prestamos.Include(p => p.Libro).Include(p => p.Usuario).ToListAsync();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Libros = new SelectList(_context.Libros.ToList(), "Id", "Titulo");
                Usuarios = new SelectList(_context.Usuarios.ToList(), "Id", "Nombre");
                PrestamosExistentes = await _context.Prestamos.Include(p => p.Libro).Include(p => p.Usuario).ToListAsync();
                return Page();
            }
            // Validación: no permitir editar el préstamo si el libro está prestado y no devuelto por otro usuario
            var prestamoActivo = await _context.Prestamos
                .Where(p => p.LibroId == Prestamo.LibroId && p.Id != Prestamo.Id && p.FechaFin == null)
                .FirstOrDefaultAsync();
            if (prestamoActivo != null)
            {
                ModelState.AddModelError("Prestamo.LibroId", "El libro seleccionado ya está prestado y no ha sido devuelto.");
                Libros = new SelectList(_context.Libros.ToList(), "Id", "Titulo");
                Usuarios = new SelectList(_context.Usuarios.ToList(), "Id", "Nombre");
                PrestamosExistentes = await _context.Prestamos.Include(p => p.Libro).Include(p => p.Usuario).ToListAsync();
                return Page();
            }
            _context.Attach(Prestamo).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Préstamo editado exitosamente.";
            return RedirectToPage("Index");
        }
    }
}
