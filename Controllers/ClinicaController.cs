using ClinicSystem.Models;
using System.Linq;
using ClinicSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicaController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public ClinicaController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        } 

        [HttpPost]
        public async Task<IActionResult> NewClinica(Clinica clinica)
        {
            _dbContext.Clinicas.Add(clinica);
            await _dbContext.SaveChangesAsync();

            return Ok(clinica);
        }

        [HttpGet]
        public async Task<IActionResult> GetClinicas()
        {
            var clinicas = await _dbContext.Clinicas.ToListAsync();

            return Ok(clinicas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var clinica = await _dbContext.Clinicas.FirstOrDefaultAsync(c => c.Id == id);

            if (clinica == null)
            {
                return NotFound();
            }

            return Ok(clinica);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClinica(int id)
        {
            var clinica = await _dbContext.Clinicas.FirstOrDefaultAsync(c => c.Id == id);

            if (clinica == null)
            {
                return NotFound();
            }

            _dbContext.Clinicas.Remove(clinica);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClinica(int id, Clinica clinicaAtualizada)
        {
            var clinicaOriginal = await _dbContext.Clinicas.FirstOrDefaultAsync(c => c.Id == id);

            if (clinicaOriginal == null)
            {
                return NotFound();
            }

            clinicaOriginal.Nome = clinicaAtualizada.Nome;
            clinicaOriginal.Cnpj = clinicaAtualizada.Cnpj;
            clinicaOriginal.Endereco = clinicaAtualizada.Endereco;
            clinicaOriginal.Telefone = clinicaAtualizada.Telefone;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}