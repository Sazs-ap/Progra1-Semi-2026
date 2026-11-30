using System.ComponentModel.DataAnnotations;
namespace webapp.Models
{
    //UI = Interfaz de Usuario => parte visible
    //UX = Experiencia de Usuario, intuitivo, facil y rapido
    public class Alumno
    {
        [Key]
        public int idAlumno { get; set; }

        public string codigo { get; set; }
        public string nombre { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string email { get; set; }
        //Relacion con la tabla matricula
        public ICollection<Matricula> Matriculas { get; set; }
    }
}
