using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TP5KidsStore.Data;
using TP5KidsStore.Helpers;

namespace TP5KidsStore.Pages.Usuarios
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;
        public LoginModel(AppDbContext context) => _context = context;

        [BindProperty] public string Email { get; set; } = null!;
        [BindProperty] public string Senha { get; set; } = null!;

        public string Mensagem { get; set; } = string.Empty;

        public IActionResult OnPost()
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == Email);
            if (usuario == null || usuario.Senha != Senha)
                {
                Mensagem = "Email ou senha inválidos!";
                return Page();
            }

            // Armazena Id e Nome do usuário na sessão
            HttpContext.Session.SetInt32("UsuarioId", usuario.UsuarioId);
            HttpContext.Session.SetString("UsuarioNome", usuario.Nome);

            return RedirectToPage("/Produtos"); ;
        }
    }
}
