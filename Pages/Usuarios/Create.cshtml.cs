using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;

namespace bibliotecaa.Pages.Usuarios
{
    public class CreateModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public CreateModel(BibliotecaContext context)
        {
            _context = context;
            Usuario = new Usuario();
        }
        [BindProperty]
        public Usuario Usuario { get; set; }
        public void OnGet() { }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();
            _context.Usuarios.Add(Usuario);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
