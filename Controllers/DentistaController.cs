using Microsoft.EntityFrameworkCore;
using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DentistaController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public DentistaController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> NewDentista(Dentista dentista)
        {
            _dbContext.Dentistas.Add(dentista);
            await _dbContext.SaveChangesAsync();

            return Ok(dentista);
        }

        [HttpGet]
        public async Task<IActionResult> GetDentistas()
        {
            var dentistas = await _dbContext.Dentistas.ToListAsync();

            return Ok(dentistas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dentista = await _dbContext.Dentistas.FirstOrDefaultAsync(u => u.Id == id);

            if (dentista == null)
            {
                return NotFound();
            }

            return Ok(dentista);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDentista(int id)
        {
            var dentista = await _dbContext.Dentistas.FirstOrDefaultAsync(u => u.Id == id);

            if (dentista == null)
            {
                return NotFound();
            }

            _dbContext.Dentistas.Remove(dentista);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDentista(int id, Dentista dentistaAtualizado)
        {
            var dentistaOriginal = await _dbContext.Dentistas.FirstOrDefaultAsync(u => u.Id == id);

            if (dentistaOriginal == null)
            {
                return NotFound();
            }

            // Ajuste as propriedades abaixo conforme os campos reais do seu model Dentista
            dentistaOriginal.Nome = dentistaAtualizado.Nome;
            dentistaOriginal.Cro = dentistaAtualizado.Cro;
            dentistaOriginal.Especialidade = dentistaAtualizado.Especialidade;
            dentistaOriginal.Ativo = dentistaAtualizado.Ativo;
            dentistaOriginal.Email = dentistaAtualizado.Email;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}