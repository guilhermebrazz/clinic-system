using Microsoft.EntityFrameworkCore;
using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecepcionistaController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public RecepcionistaController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> NewRecepcionista(Recepcionista recepcionista)
        {
            _dbContext.Recepcionistas.Add(recepcionista);
            await _dbContext.SaveChangesAsync();

            return Ok(recepcionista);
        }

        [HttpGet]
        public async Task<IActionResult> GetRecepcionistas()
        {
            var recepcionistas = await _dbContext.Recepcionistas.ToListAsync();

            return Ok(recepcionistas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var recepcionista = await _dbContext.Recepcionistas.FirstOrDefaultAsync(u => u.Id == id);

            if (recepcionista == null)
            {
                return NotFound();
            }

            return Ok(recepcionista);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecepcionista(int id)
        {
            var recepcionista = await _dbContext.Recepcionistas.FirstOrDefaultAsync(u => u.Id == id);

            if (recepcionista == null)
            {
                return NotFound();
            }

            _dbContext.Recepcionistas.Remove(recepcionista);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRecepcionista(int id, Recepcionista recepcionistaAtualizado)
        {
            var recepcionistaOriginal = await _dbContext.Recepcionistas.FirstOrDefaultAsync(u => u.Id == id);

            if (recepcionistaOriginal == null)
            {
                return NotFound();
            }

            // Ajuste as propriedades abaixo conforme os campos reais do seu model Recepcionista
            recepcionistaOriginal.Nome = recepcionistaAtualizado.Nome;
            recepcionistaOriginal.Ativo = recepcionistaAtualizado.Ativo;
            recepcionistaOriginal.Email = recepcionistaAtualizado.Email;
            recepcionistaOriginal.Turno = recepcionistaAtualizado.Turno;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}