using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;

namespace bibliotecaa.Pages.Usuarios
{
    public class DeleteModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public DeleteModel(BibliotecaContext context)
        {
            _context = context;
            Usuario = new Usuario();
        }
        [BindProperty]
        public Usuario Usuario { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Usuario = await _context.Usuarios.FindAsync(id);
            if (Usuario == null)
                return NotFound();
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
