using Microsoft.EntityFrameworkCore;
using ClinicSystem.Data;
using ClinicSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacienteController : ControllerBase
    {
         private readonly AppDbContext _dbContext;

        public PacienteController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        } 

        [HttpPost]
        public async Task<IActionResult> NewPaciente(Paciente paciente)
        {
            _dbContext.Pacientes.Add(paciente);
            await _dbContext.SaveChangesAsync();

            return Ok(paciente);
        }

        [HttpGet]
        public async Task<IActionResult> GetPacientes()
        {
            var pacientes = await _dbContext.Pacientes.ToListAsync();

            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var paciente = await _dbContext.Pacientes.FirstOrDefaultAsync(u => u.Id == id);

            if (paciente == null)
            {
                return NotFound();
            }

            return Ok(paciente);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaciente(int id)
        {
            var paciente = await _dbContext.Pacientes.FirstOrDefaultAsync(u => u.Id == id);

            if (paciente == null)
            {
                return NotFound();
            }

            _dbContext.Pacientes.Remove(paciente);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePaciente(int id, Paciente pacienteAtualizado)
        {
            var pacienteOriginal = await _dbContext.Pacientes.FirstOrDefaultAsync(u => u.Id == id);

            if (pacienteOriginal == null)
            {
                return NotFound();
            }

            pacienteOriginal.Nome = pacienteAtualizado.Nome;
            pacienteOriginal.Email = pacienteAtualizado.Email;
            pacienteOriginal.Data_nascimento = pacienteAtualizado.Data_nascimento;
            pacienteOriginal.Cpf = pacienteAtualizado.Cpf;
            pacienteOriginal.Telefone = pacienteAtualizado.Telefone;
            pacienteOriginal.Endereco = pacienteAtualizado.Endereco;
            pacienteOriginal.Observacoes = pacienteAtualizado.Observacoes;

            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}