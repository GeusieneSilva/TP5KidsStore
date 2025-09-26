using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TP5KidsStore.DTO;
using TP5KidsStore.Services;

namespace TP5KidsStore.Pages.Usuarios
{
    public class CadastroModel : PageModel
    {
        private readonly UsuarioService _usuarioService;

        public CadastroModel(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [BindProperty]
        public UsuarioDTO Usuario { get; set; } = new UsuarioDTO();

        public string Mensagem { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Mensagem = "Dados inválidos!";
                    return Page();
            }

            await _usuarioService.CadastrarUsuarioAsync(Usuario);
            TempData["MensagemSucesso"] = "Usuário cadastrado com sucesso! Agora faça login.";
            return RedirectToPage("/Usuarios/Login");
        }
    }
}
