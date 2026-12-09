using System;
using System.Collections.Generic;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class Vehiculo
{
    public int IdVehiculo { get; set; }

    public string Placa { get; set; } = null!;

    public string Marca { get; set; } = null!;

    public string Modelo { get; set; } = null!;

    public string Color { get; set; } = null!;

    public string Marbete { get; set; } = null!;

    public int IdHabitantes { get; set; }

    public virtual Habitante IdHabitantesNavigation { get; set; } = null!;
}
