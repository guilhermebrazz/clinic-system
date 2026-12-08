using Microsoft.EntityFrameworkCore;
using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProcedimentoController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public ProcedimentoController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> NewProcedimento(Procedimento procedimento)
        {
            _dbContext.Procedimentos.Add(procedimento);
            await _dbContext.SaveChangesAsync();

            return Ok(procedimento);
        }

        [HttpGet]
        public async Task<IActionResult> GetProcedimentos()
        {
            var procedimentos = await _dbContext.Procedimentos.ToListAsync();

            return Ok(procedimentos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var procedimento = await _dbContext.Procedimentos.FirstOrDefaultAsync(u => u.Id == id);

            if (procedimento == null)
            {
                return NotFound();
            }

            return Ok(procedimento);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProcedimento(int id)
        {
            var procedimento = await _dbContext.Procedimentos.FirstOrDefaultAsync(u => u.Id == id);

            if (procedimento == null)
            {
                return NotFound();
            }

            _dbContext.Procedimentos.Remove(procedimento);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProcedimento(int id, Procedimento procedimentoAtualizado)
        {
            var procedimentoOriginal = await _dbContext.Procedimentos.FirstOrDefaultAsync(u => u.Id == id);

            if (procedimentoOriginal == null)
            {
                return NotFound();
            }

            // Ajuste as propriedades abaixo conforme os campos reais do seu model Procedimento
            procedimentoOriginal.Nome = procedimentoAtualizado.Nome;
            procedimentoOriginal.Valor = procedimentoAtualizado.Valor;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}