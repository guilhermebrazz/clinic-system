using ClinicSystem.Models;
using Microsoft.EntityFrameworkCore; 

namespace ClinicSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options){}
        public DbSet<Clinica> Clinicas { get; set; }
    }
}