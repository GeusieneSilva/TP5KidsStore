using Microsoft.EntityFrameworkCore;
using TP5KidsStore.Data;
using TP5KidsStore.DTO;
using TP5KidsStore.Models;

namespace TP5KidsStore.Services
{
    public class UsuarioService
    {
        private readonly AppDbContext _context;

        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> CadastrarUsuarioAsync(UsuarioDTO dto)
        {
            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Senha = dto.Senha,
                Telefone = dto.Telefone
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario> AutenticarAsync(string email, string senha) => await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email && u.Senha == senha);
    }
}
