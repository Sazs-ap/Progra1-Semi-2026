using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Aportacione
{
    public int IdAportacion { get; set; }

    public int IdHabitantes { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public DateOnly? Fecha { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Concepto { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string? NumComprobante { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Estado { get; set; } = null!;

    [ValidateNever]
    public virtual Habitante IdHabitantesNavigation { get; set; } = null!;
}
