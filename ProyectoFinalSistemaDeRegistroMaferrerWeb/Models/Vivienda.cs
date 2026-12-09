using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Vivienda
{
    public int IdVivienda { get; set; }

    public string NumeroCasa { get; set; } = null!;

    public string Pasaje { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public decimal CuotaMensual { get; set; }

    public int? IdHabitantes { get; set; }

    public virtual Habitante? IdHabitantesNavigation { get; set; }
}
