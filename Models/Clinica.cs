using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClinicSystem.Models
{
    public class Clinica
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cnpj { get; set; }
        private string _telefone;
        public string Telefone
        { 
            get { return _telefone; }
            set {_telefone = Regex.Replace(value, @"/D", "");}
        }
        public string Endereco { get; set; }
        public List<Usuario> Usuarios { get; set; } = new();
    }
}