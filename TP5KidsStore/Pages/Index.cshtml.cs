using Microsoft.AspNetCore.Mvc.RazorPages;
using TP5KidsStore.Data;
using Microsoft.AspNetCore.Http;

namespace TP5KidsStore.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context) => _context = context;

        public string? NomeUsuario { get; set; }

        public void OnGet()
        {
            NomeUsuario = HttpContext.Session.GetString("UsuarioNome");
        }
    }
}
