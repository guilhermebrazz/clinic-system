using ClinicSystem.Models;
using Microsoft.EntityFrameworkCore; 

namespace ClinicSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options){}
        public DbSet<Clinica> Clinicas { get; set; }
        public DbSet<Usuario> Usuarios {get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Procedimento> Procedimentos { get; set; }
    }
}