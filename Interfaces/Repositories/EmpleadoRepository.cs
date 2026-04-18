// @author Wilhelm Alcerro

using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Data;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Interfaces;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly AppDbContext _context;

        public EmpleadoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Empleado> GetAll()
        {
            return _context.Empleados.Include(e => e.TipoEmpleado).ToList();
        }

        public Empleado? GetById(int id)
        {
            return _context.Empleados.Include(e => e.TipoEmpleado)
                .FirstOrDefault(e => e.Id == id);
        }

        public void Add(Empleado empleado)
        {
            _context.Empleados.Add(empleado);
            _context.SaveChanges();
        }

        public void Update(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var empleado = _context.Empleados.Find(id);
            if (empleado != null)
            {
                empleado.Activo = false;
                _context.SaveChanges();
            }
        }
    }
}