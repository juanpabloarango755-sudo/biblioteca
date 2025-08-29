using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace bibliotecaa.Pages.Prestamos
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public IndexModel(BibliotecaContext context)
        {
            _context = context;
            Prestamos = new List<Prestamo>();
        }
        public IList<Prestamo> Prestamos { get; set; }
        public async Task OnGetAsync()
        {
            Prestamos = await _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .ToListAsync();
        }
    }
}
