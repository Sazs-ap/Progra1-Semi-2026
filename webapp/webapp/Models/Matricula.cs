using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapp.Models
{
    public class Matricula
    {
        [Key]
        public int idMatricula {  get; set; }
        public int idAlumno {  get; set; } //llaves foraneas fk_matricula_alumnos
        public int idPeriodo {  get; set; }//llaves foraneas fk_matricula_periodos
        public DateTime fecha { get; set; }
        //Relacion con la tabla alumnos
        [ForeignKey("idAlumno")]
        public Alumno? Alumno { get; set; }
        //Relacion con la tabla periodos
        [ForeignKey("idPeriodo")]
        public Periodo? Periodo { get; set; }
    }
}
