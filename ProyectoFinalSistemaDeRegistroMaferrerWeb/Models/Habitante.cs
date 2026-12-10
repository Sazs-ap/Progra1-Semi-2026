using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Habitante
{
    public int IdHabitantes { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Codigo { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string? Direccion { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string? Telefono { get; set; }

    [ValidateNever]
    public virtual ICollection<Aportacione> Aportaciones { get; set; } = new List<Aportacione>();

    [ValidateNever]
    public virtual ICollection<Incidente> Incidentes { get; set; } = new List<Incidente>();

    [ValidateNever]
    public virtual ICollection<Reservacione> Reservaciones { get; set; } = new List<Reservacione>();

    [ValidateNever]
    public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();

    [ValidateNever]
    public virtual ICollection<Visitante> Visitantes { get; set; } = new List<Visitante>();

    [ValidateNever]
    public virtual ICollection<Vivienda> Vivienda { get; set; } = new List<Vivienda>();
}
