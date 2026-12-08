using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace ClinicSystem.Models
{
    public class Paciente
    {
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; }
        public string Email { get; set; }
        [Required]
        public DateOnly Data_nascimento { get; set; }
        private string _cpf;
        [Required]
        public string Cpf
        {
            get { return _cpf; } 
            set {_cpf = Regex.Replace(value, @"/D", "");} 
        }
        private string _telefone;
        public string Telefone
        { 
            get { return _telefone; }
            set {_telefone = Regex.Replace(value, @"/D", "");}
        }
        public string Endereco { get; set; }
        public string Observacoes { get; set; }
        public DateOnly Criado_em { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        [Column("Criado_por_id_usuario")]
        public int UsuarioId { get; set; }
        [ForeignKey(nameof(UsuarioId))]
        public Usuario Usuario { get; set; } = null;
    }
}