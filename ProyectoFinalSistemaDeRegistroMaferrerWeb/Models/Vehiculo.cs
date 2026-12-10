using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Vehiculo
{
    public int IdVehiculo { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Placa { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Marca { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Modelo { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Color { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Marbete { get; set; } = null!;

    public int IdHabitantes { get; set; }

    [ValidateNever]
    public virtual Habitante IdHabitantesNavigation { get; set; } = null!;
}
