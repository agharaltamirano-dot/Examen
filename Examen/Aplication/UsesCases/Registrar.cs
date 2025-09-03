using Domai.Entities;
using Domai.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UsesCases
{
    public class Registrar
    {
        private readonly IEmpleadoRepositorio _empleadoRepositorio;
        public Registrar(IEmpleadoRepositorio empleadoRepositorio)
        {
            _empleadoRepositorio = empleadoRepositorio;
        }
        public async Task Ejecutar(string Nombre)
        {
            var Empleado = new Empleado { Nombre = Nombre };
            await _empleadoRepositorio.Crear(Empleado);
        }
    }
}