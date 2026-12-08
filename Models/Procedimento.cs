using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClinicSystem.Models
{
    public class Procedimento
    {
        public int Id { get; set; }
        public int ClinicaId { get; set; }
        public Clinica Clinica { get; set; } = null;
        public string Nome { get; set; }
        public double Valor { get; set; }
    }
}