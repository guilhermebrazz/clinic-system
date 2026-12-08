using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicSystem.Enums;

namespace ClinicSystem.Models
{
    public abstract class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha_hash { get; private set; }
        public Papel Admin { get; private set; }
        public bool Ativo { get; set; } = true;
        public int ClinicaId { get; private set; }
        public Clinica Clinica { get; set; } = null;
    }
}