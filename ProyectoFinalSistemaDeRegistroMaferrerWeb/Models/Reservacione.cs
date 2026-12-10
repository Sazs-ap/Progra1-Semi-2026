using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Reservacione
{
    public int IdReservacion { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string AreaComun { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public DateOnly FechaEvento { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string HoraInicio { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string HoraFin { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Estado { get; set; } = null!;

    public int IdHabitantes { get; set; }

    [ValidateNever]
    public virtual Habitante IdHabitantesNavigation { get; set; } = null!;
}
