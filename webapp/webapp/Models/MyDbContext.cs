using Microsoft.EntityFrameworkCore;
namespace webapp.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext() { }
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<Docente> Docentes { get; set; }
        public DbSet<Periodo> Periodos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Alumno>().HasKey(a=>a.idAlumno);
            modelBuilder.Entity<Materia>().HasKey(a=>a.idMateria);
            modelBuilder.Entity<Docente>().HasKey(a=>a.idDocente);
            modelBuilder.Entity<Periodo>().HasKey(a=>a.idPeriodo);
            modelBuilder.Entity<Matricula>().HasKey(a=>a.idMatricula);

            //Relacion de matricula con alumnos
            modelBuilder.Entity<Matricula>()
                .HasOne(a=>a.Alumno)
                .WithMany(a=>a.Matriculas)
                .HasForeignKey(m=>m.idAlumno)
                .OnDelete(DeleteBehavior.Cascade);

            //Relacion de matricula con periodos
            modelBuilder.Entity<Matricula>()
                .HasOne(a => a.Periodo)
                .WithMany(a => a.Matriculas)
                .HasForeignKey(m => m.idPeriodo)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
