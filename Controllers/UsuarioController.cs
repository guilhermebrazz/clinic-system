using Microsoft.EntityFrameworkCore;
using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
         private readonly AppDbContext _dbContext;

        public UsuarioController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        } 

        [HttpPost]
        public async Task<IActionResult> NewUsuario(Usuario usuario)
        {
            _dbContext.Usuarios.Add(usuario);
            await _dbContext.SaveChangesAsync();

            return Ok(usuario);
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

            if (usuario == null)
            {
                return NotFound();
            }

            return Ok(usuario);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
            {
                return NotFound();
            }

            _dbContext.Usuarios.Remove(usuario);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUsuario(int id, Usuario usuarioAtualizado)
        {
            var usuarioOriginal = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuarioOriginal == null)
            {
                return NotFound();
            }

            usuarioOriginal.Nome = usuarioAtualizado.Nome;
            usuarioOriginal.Ativo = usuarioAtualizado.Ativo;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
