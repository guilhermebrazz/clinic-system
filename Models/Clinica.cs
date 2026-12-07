using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClinicSystem.Models
{
    public class Clinica
    {
        public int id { get; set; }
        public string nome { get; set; }
        public string cnpj { get; set; }
        private string _telefone;
        public string telefone
        { 
            get { return _telefone; }
            set {_telefone = Regex.Replace(value, @"/D", "");}
        }
        public string endereco { get; set; }
    }
}