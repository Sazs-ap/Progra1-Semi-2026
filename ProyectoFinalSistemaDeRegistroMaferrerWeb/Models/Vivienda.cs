using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Vivienda
{
    public int IdVivienda { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string NumeroCasa { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Pasaje { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Estado { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public decimal CuotaMensual { get; set; }

    public int? IdHabitantes { get; set; }

    [ValidateNever]
    public virtual Habitante? IdHabitantesNavigation { get; set; }
}
