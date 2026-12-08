using Microsoft.EntityFrameworkCore;
using ClinicSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    public record UsuarioUpdateDto(string Nome, bool Ativo);

    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public UsuarioController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsuarios()
        {
            var usuarios = await _dbContext.Usuarios.ToListAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUsuario(int id, UsuarioUpdateDto dados)
        {
            var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null) return NotFound();

            usuario.Nome = dados.Nome;
            usuario.Ativo = dados.Ativo;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null) return NotFound();

            _dbContext.Usuarios.Remove(usuario);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}