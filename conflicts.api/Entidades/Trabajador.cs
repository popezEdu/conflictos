using System;

namespace conflicts.api.Entidades;

public class Trabajador
{
    public Guid Id { get; set; }
    public required string Nombre { get; set; }
    public required string Apellidos { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaUltimaModificacion { get; set; }
}
