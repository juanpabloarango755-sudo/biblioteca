using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using bibliotecaa.Models;
using bibliotecaa.Data;
using System.Threading.Tasks;

namespace bibliotecaa.Pages.Libros
{
    public class CreateModel : PageModel
    {
        private readonly BibliotecaContext _context;
        public CreateModel(BibliotecaContext context)
        {
            _context = context;
            Libro = new Libro();
        }
        [BindProperty]
        public Libro Libro { get; set; }
        public void OnGet() { }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();
            _context.Libros.Add(Libro);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
