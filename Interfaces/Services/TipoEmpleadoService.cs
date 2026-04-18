// @author Wilhelm Alcerro

using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Interfaces;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models;

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Services
{
    public class TipoEmpleadoService
    {
        private readonly ITipoEmpleadoRepository _repository;

        public TipoEmpleadoService(ITipoEmpleadoRepository repository)
        {
            _repository = repository;
        }

        public List<TipoEmpleado> GetAll()
        {
            return _repository.GetAll();
        }

        public TipoEmpleado? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Create(TipoEmpleado tipoEmpleado)
        {
            if (string.IsNullOrWhiteSpace(tipoEmpleado.Nombre))
                throw new Exception("El nombre del tipo de empleado no puede estar vacío.");

            tipoEmpleado.Activo = true;
            tipoEmpleado.FechaAgrega = DateTime.Now;
            _repository.Add(tipoEmpleado);
        }

        public void Update(TipoEmpleado tipoEmpleado)
        {
            if (string.IsNullOrWhiteSpace(tipoEmpleado.Nombre))
                throw new Exception("El nombre del tipo de empleado no puede estar vacío.");

            _repository.Update(tipoEmpleado);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}