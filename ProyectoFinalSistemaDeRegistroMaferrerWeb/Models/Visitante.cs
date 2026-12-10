using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Visitante
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public DateTime HoraEntrada { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string NombreVisitante { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string NumeroCasa { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Motivo { get; set; } = null!;

    public DateTime? HoraSalida { get; set; }

    public int? IdHabitantes { get; set; }

    [ValidateNever]
    public virtual Habitante? IdHabitantesNavigation { get; set; }
}

