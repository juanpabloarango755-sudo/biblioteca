using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;

namespace bibliotecaa.Pages.Prestamos
{
    public class CreateModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public CreateModel(BibliotecaContext context)
        {
            _context = context;
            Prestamo = new Prestamo();
            Libros = new SelectList(Enumerable.Empty<Libro>(), "Id", "Titulo");
            Usuarios = new SelectList(Enumerable.Empty<Usuario>(), "Id", "Nombre");
            Mensaje = string.Empty;
        }
        [BindProperty]
        public Prestamo Prestamo { get; set; }
        public SelectList Libros { get; set; }
        public SelectList Usuarios { get; set; }
        public string Mensaje { get; set; }
        public void OnGet()
        {
            Libros = new SelectList(_context.Libros.ToList(), "Id", "Titulo");
            Usuarios = new SelectList(_context.Usuarios.ToList(), "Id", "Nombre");
        }
        public async Task<IActionResult> OnPostAsync()
        {
            Libros = new SelectList(_context.Libros.ToList(), "Id", "Titulo");
            Usuarios = new SelectList(_context.Usuarios.ToList(), "Id", "Nombre");
            if (!ModelState.IsValid)
                return Page();
            // Validación: no permitir préstamo de libro si ya está prestado y no devuelto
            var prestamoActivo = _context.Prestamos.Any(p => p.LibroId == Prestamo.LibroId && p.FechaFin == null);
            if (prestamoActivo)
            {
                Mensaje = "El libro seleccionado ya está prestado y no ha sido devuelto.";
                return Page();
            }
            _context.Prestamos.Add(Prestamo);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Préstamo registrado exitosamente.";
            return RedirectToPage("Index");
        }
    }
}
