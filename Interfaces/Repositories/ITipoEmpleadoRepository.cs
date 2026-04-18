// @author Wilhelm Alcerro

using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models;

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Interfaces
{
    public interface ITipoEmpleadoRepository
    {
        List<TipoEmpleado> GetAll();
        TipoEmpleado? GetById(int id);
        void Add(TipoEmpleado tipoEmpleado);
        void Update(TipoEmpleado tipoEmpleado);
        void Delete(int id);
    }
}