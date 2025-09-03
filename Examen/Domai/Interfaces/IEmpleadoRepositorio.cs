using Domai.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domai.Interfaces
{
    public  interface IEmpleadoRepositorio
    {
        Task<IEnumerable<Empleado>> ObtenerTodos();
        Task<Empleado?> ObtenerPorUid(Guid uid);
        Task Crear(Empleado empleado);
        Task Actualizar(Empleado empleado);
        Task Listar(Guid uid);
    }
}
