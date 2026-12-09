using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Reservacione
{
    public int IdReservacion { get; set; }

    public string AreaComun { get; set; } = null!;

    public DateOnly FechaEvento { get; set; }

    public string HoraInicio { get; set; } = null!;

    public string HoraFin { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public int IdHabitantes { get; set; }

    public virtual Habitante IdHabitantesNavigation { get; set; } = null!;
}
