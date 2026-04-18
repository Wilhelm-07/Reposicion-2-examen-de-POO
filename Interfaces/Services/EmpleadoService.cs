// @author Wilhelm Alcerro

using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Interfaces;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models;

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Services
{
    public class EmpleadoService
    {
        private readonly IEmpleadoRepository _repository;

        public EmpleadoService(IEmpleadoRepository repository)
        {
            _repository = repository;
        }

        public List<Empleado> GetAll()
        {
            return _repository.GetAll();
        }

        public Empleado? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Create(Empleado empleado)
        {
            ValidarEmpleado(empleado);
            empleado.Activo = true;
            empleado.FechaAgrega = DateTime.Now;
            _repository.Add(empleado);
        }

        public void Update(Empleado empleado)
        {
            ValidarEmpleado(empleado);
            _repository.Update(empleado);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        private void ValidarEmpleado(Empleado empleado)
        {
            if (string.IsNullOrWhiteSpace(empleado.NombreCompleto))
                throw new Exception("NombreCompleto no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(empleado.NumeroIdentidad) || empleado.NumeroIdentidad.Length != 13)
                throw new Exception("La identidad no puede estar vacía y debe tener 13 caracteres.");

            if (string.IsNullOrWhiteSpace(empleado.Telefono) || empleado.Telefono.Length < 8)
                throw new Exception("El teléfono no puede estar vacío y debe tener al menos 8 dígitos.");

            if (empleado.FechaNacimiento > DateTime.Now)
                throw new Exception("La fecha de nacimiento no puede ser mayor a la actual.");

            if (empleado.FechaContratacion > DateTime.Now)
                throw new Exception("La fecha de contratación no puede ser mayor a la actual.");
        }
    }
}