using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace bibliotecaa.Pages.Usuarios
{
    public class EditModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public EditModel(BibliotecaContext context)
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
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();
            _context.Attach(Usuario).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
