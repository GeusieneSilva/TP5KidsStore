using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TP5KidsStore.Pages.Usuarios
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnPost()
        {
            // Limpa a sessão do usuário
            HttpContext.Session.Clear();

            // Redireciona para a página inicial
            return RedirectToPage("/Index");
        }
    }
}

