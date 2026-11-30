using System.ComponentModel.DataAnnotations;

namespace webapp.Models
{
    public class Periodo
    {
        [Key]
        public int idPeriodo { get; set; }
        public DateTime fecha { get; set; }
        public string periodo {  get; set; }

        //Relacion con la tabla matricula
        public ICollection<Matricula> Matriculas { get; set; }
    }
}
