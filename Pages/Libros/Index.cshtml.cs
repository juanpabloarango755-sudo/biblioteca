using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace bibliotecaa.Pages.Libros
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public IndexModel(BibliotecaContext context)
        {
            _context = context;
            Libros = new List<Libro>();
        }
        public IList<Libro> Libros { get; set; }
        public async Task OnGetAsync()
        {
            Libros = await _context.Libros.ToListAsync();
        }
    }
}
