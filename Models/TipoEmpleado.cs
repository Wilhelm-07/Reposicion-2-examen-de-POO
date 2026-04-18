// @author Wilhelm Alcerro

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models
{
    public class TipoEmpleado
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
        public DateTime FechaAgrega { get; set; } = DateTime.Now;
    }
}