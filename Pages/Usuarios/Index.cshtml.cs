using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace bibliotecaa.Pages.Usuarios
{
    public class IndexModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public IndexModel(BibliotecaContext context)
        {
            _context = context;
            Usuarios = new List<Usuario>();
        }
        public IList<Usuario> Usuarios { get; set; }
        public async Task OnGetAsync()
        {
            Usuarios = await _context.Usuarios.ToListAsync();
        }
    }
}
