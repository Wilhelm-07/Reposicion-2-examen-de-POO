// @author Wilhelm Alcerro

using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Data;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Interfaces;
using _20211900034_WilhelmMijailAlcerroSierra_WebApi.Models;

namespace _20211900034_WilhelmMijailAlcerroSierra_WebApi.Repositories
{
    public class TipoEmpleadoRepository : ITipoEmpleadoRepository
    {
        private readonly AppDbContext _context;

        public TipoEmpleadoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<TipoEmpleado> GetAll()
        {
            return _context.TiposEmpleados.ToList();
        }

        public TipoEmpleado? GetById(int id)
        {
            return _context.TiposEmpleados.Find(id);
        }

        public void Add(TipoEmpleado tipoEmpleado)
        {
            _context.TiposEmpleados.Add(tipoEmpleado);
            _context.SaveChanges();
        }

        public void Update(TipoEmpleado tipoEmpleado)
        {
            _context.TiposEmpleados.Update(tipoEmpleado);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var tipoEmpleado = _context.TiposEmpleados.Find(id);
            if (tipoEmpleado != null)
            {
                tipoEmpleado.Activo = false;
                _context.SaveChanges();
            }
        }
    }
}