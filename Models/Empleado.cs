// @author Wilhelm Alcerro

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models
{
    public class Empleado
    {
        public int Id { get; set; }

        public int TipoEmpleadoId { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string NumeroIdentidad { get; set; }

        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaContratacion { get; set; }

        public string Telefono { get; set; }

        public bool Activo { get; set; } = true;
        public DateTime FechaAgrega { get; set; } = DateTime.Now;

        // Relación
        public TipoEmpleado TipoEmpleado { get; set; }
    }
}