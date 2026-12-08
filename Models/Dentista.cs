using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClinicSystem.Models
{
    public class Dentista : Usuario
    {
        public string Cro { get; set; }
        public string Especialidade { get; set; }
    }
}