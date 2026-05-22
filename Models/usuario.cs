using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AspNetCoreGeneratedDocument;

namespace bibliotec_mvc_dev.Models
{
    public class usuario
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(20)]

        public string Matricula { get; set; } = null!;

        public bool Ativo { get; set; }
        [Required]
        [StringLength(100)]

        public string Nome { get; set; } = null!;


        [Required]
        [StringLength(100)]

        public string Email { get; set; } = null!;


        [Required]
        [StringLength(50)]

        public string Senha { get; set; } = null!;

        [Required]
        [StringLength(11)]


        public string NumCel { get; set; } = null!;

        public string TipoBib { get; set; } = null!; //0 ou false = alno, 1 ou true = bibliotecaria 
 public string ICollection<Reserva> Reservas Myproperty { get; set; } = new List<BASE_BaseCSHTML_BaseCSHTML_ListaReservas>();










    }
}