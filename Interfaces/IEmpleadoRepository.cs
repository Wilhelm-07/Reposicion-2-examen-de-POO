// @author Wilhelm Alcerro

using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models;

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Interfaces
{
    public interface IEmpleadoRepository
    {
        List<Empleado> GetAll();
        Empleado? GetById(int id);
        void Add(Empleado empleado);
        void Update(Empleado empleado);
        void Delete(int id);
    }
}