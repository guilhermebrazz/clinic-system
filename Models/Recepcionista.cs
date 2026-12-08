using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClinicSystem.Enums;

namespace ClinicSystem.Models
{
    public class Recepcionista : Usuario
    {
        public Turno Turno { get; set; }
    }
}