using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Incidente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public DateOnly Fecha { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Tipo { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Lugar { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Estado { get; set; } = null!;

    public int? IdHabitantes { get; set; }

    [ValidateNever]
    public virtual Habitante? IdHabitantesNavigation { get; set; }
}
