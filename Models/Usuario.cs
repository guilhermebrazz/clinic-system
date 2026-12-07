using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicSystem.Enums;

namespace ClinicSystem.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Senha_hash { get; set; }
        public Papel Admin { get; set; }
        public bool Ativo { get; set; } = true;
        public int ClinicaId { get; set; }
        public Clinica Clinica { get; set; } = null;
    }
}