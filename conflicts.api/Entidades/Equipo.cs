using System;

namespace conflicts.api.Entidades;

public class Equipo
{
    public Guid Id { get; set; }
    public required string Nombre { get; set; }
    public DateTime Fecha { get; set; }
    public int CantidadVacunas { get; set; }
}
