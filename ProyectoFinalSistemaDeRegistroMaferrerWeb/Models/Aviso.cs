using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Aviso
{
    public int IdAviso { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Titulo { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Contenido { get; set; } = null!;

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public DateTime FechaPublicacion { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio.")]
    public string Prioridad { get; set; } = null!;
}
