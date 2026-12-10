using ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Data
{
    public static class DbInitializer
    {
        public static void Inicializar(MaferrerDbContext db)
        {
            if (db.Habitantes.Count() >= 10) return;

            var datos = new[]
            {
                ("H001","Juan Pérez","Pasaje 1, Casa 1","7101-1101"), ("H002","María López","Pasaje 1, Casa 2","7102-1102"),
                ("H003","Ángel Zelaya","Pasaje 1, Casa 3","7103-1103"), ("H004","Carlos Mendoza","Pasaje 1, Casa 4","7120-4401"),
                ("H005","Ana Sofía Rivas","Pasaje 1, Casa 5","7231-5502"), ("H006","Roberto Flores","Pasaje 1, Casa 6","7845-1103"),
                ("H007","Elena Martínez","Pasaje 2, Casa 7","7412-8804"), ("H008","José Luis Castro","Pasaje 2, Casa 8","7698-3305"),
                ("H009","Gabriela Orellana","Pasaje 2, Casa 9","7521-9906"), ("H010","Manuel Hernández","Pasaje 3, Casa 10","7310-6607"),
                ("H011","Claudia Lemus","Pasaje 3, Casa 11","7980-2208"), ("H012","Fernando Aguilar","Pasaje 3, Casa 12","7015-7709"),
                ("H013","Patricia Gómez","Pasaje 4, Casa 13","7654-1210"), ("H014","Ricardo Portillo","Pasaje 4, Casa 14","7890-3411"),
                ("H015","Verónica Mejía","Pasaje 4, Casa 15","7234-5612"), ("H016","Oscar Alvarado","Pasaje 5, Casa 16","7456-7813"),
                ("H017","Lucía Morales","Pasaje 5, Casa 17","7678-9014"), ("H018","Daniel Vásquez","Pasaje 5, Casa 18","7812-3415"),
                ("H019","Silvia Ramírez","Pasaje 6, Casa 19","7934-5616"), ("H020","Héctor Domínguez","Pasaje 6, Casa 20","7156-7817")
            };

            foreach (var d in datos)
                if (!db.Habitantes.Any(h => h.Codigo == d.Item1))
                    db.Habitantes.Add(new Habitante { Codigo = d.Item1, Nombre = d.Item2, Direccion = d.Item3, Telefono = d.Item4 });
            db.SaveChanges();

            var lista = db.Habitantes.OrderBy(h => h.IdHabitantes).Take(20).ToList();
            string[] marcas = { "Toyota", "Honda", "Nissan", "Hyundai", "Kia" };
            string[] modelos = { "Corolla", "Civic", "Sentra", "Elantra", "Rio" };
            string[] colores = { "Blanco", "Gris", "Negro", "Azul" };
            string[] visNombres = { "Mario Quintanilla", "Sofía Zelaya", "Diego Benítez", "Laura Portillo", "Kevin Sandoval" };
            string[] visMotivos = { "Visita Familiar", "Entrega de Paquete", "Servicio Técnico", "Reunión Social" };
            string[] incTipos = { "Falla de Luminaria", "Ruido Excesivo", "Fuga de Agua", "Acceso No Autorizado" };
            string[] areas = { "Casa Comunal", "Cancha Deportiva", "Área de Piscina / Parque" };
            string[] prioridades = { "Informativo", "Importante", "Urgente" };

            for (int i = 0; i < lista.Count; i++)
            {
                int n = i + 1;
                int idH = lista[i].IdHabitantes;
                string casa = $"C-{n:D2}";
                string pasaje = $"Pasaje {((n - 1) / 4) + 1}";

                if (!db.Viviendas.Any())
                    db.Viviendas.Add(new Vivienda { NumeroCasa = casa, Pasaje = pasaje, Estado = n % 5 == 0 ? "Alquilada" : "Habitada", CuotaMensual = 25.00m, IdHabitantes = idH });

                if (!db.Vehiculos.Any())
                    db.Vehiculos.Add(new Vehiculo { Placa = $"P-{100 + n}-{200 + n}", Marca = marcas[i % 5], Modelo = modelos[i % 5], Color = colores[i % 4], Marbete = $"MRB-2026-{n:D3}", IdHabitantes = idH });

                if (!db.Aportaciones.Any())
                    db.Aportaciones.Add(new Aportacione { IdHabitantes = idH, Fecha = DateOnly.FromDateTime(DateTime.Today.AddDays(-n)), Concepto = "Cuota de Mantenimiento Mensual", Monto = 25.00m, NumComprobante = $"REC-{1000 + n}", Estado = n % 4 == 0 ? "Pendiente" : "Solvente" });

                if (!db.Incidentes.Any())
                    db.Incidentes.Add(new Incidente { IdHabitantes = idH, Fecha = DateOnly.FromDateTime(DateTime.Today.AddDays(-n)), Tipo = incTipos[i % 4], Lugar = pasaje, Descripcion = $"Reporte #{n} atendido por vigilancia.", Estado = n % 3 == 0 ? "Pendiente" : "Resuelto" });

                if (!db.Visitantes.Any())
                    db.Visitantes.Add(new Visitante { IdHabitantes = idH, NombreVisitante = visNombres[i % 5], NumeroCasa = casa, Motivo = visMotivos[i % 4], HoraEntrada = DateTime.Now.AddHours(-n * 2), HoraSalida = n <= 3 ? null : DateTime.Now.AddHours(-n * 2 + 1) });

                if (!db.Reservaciones.Any())
                    db.Reservaciones.Add(new Reservacione { IdHabitantes = idH, AreaComun = areas[i % 3], FechaEvento = DateOnly.FromDateTime(DateTime.Today.AddDays(n)), HoraInicio = "14:00", HoraFin = "18:00", Estado = n % 4 == 0 ? "Pendiente" : "Confirmada" });

                if (!db.Avisos.Any())
                    db.Avisos.Add(new Aviso { Titulo = $"Comunicado Residencial #{n}", Contenido = "Se informa a los residentes tomar las medidas correspondientes en los horarios establecidos.", FechaPublicacion = DateTime.Now.AddDays(-n), Prioridad = prioridades[i % 3] });
            }
            db.SaveChanges();
        }
    }
}
