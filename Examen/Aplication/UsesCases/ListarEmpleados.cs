using Domai.Entities;
using Domai.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UsesCases
{
    public class ListarEmpleados
    {
        private readonly IEmpleadoRepositorio _empleadoRepositorio;
        public ListarEmpleados(IEmpleadoRepositorio empleadoRepositorio)
        {
            _empleadoRepositorio = empleadoRepositorio;
        }
        public async Task<IEnumerable<Empleado>> Ejecutar()
        {
            return await _empleadoRepositorio.ObtenerTodos();
        }
    }
}
