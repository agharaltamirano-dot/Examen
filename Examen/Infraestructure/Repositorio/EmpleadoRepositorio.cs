using Domai.Entities;
using Domai.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Infraestructure.Repositorio.EmpleadoRepositorio;

namespace Infraestructure.Repositorio
{
    public class EmpleadoRepositorio : IEmpleadoRepositorio
    {
       
            private readonly BdContext _context;

            public EmpleadoRepositorio(BdContext context)
            {
                _context = context;
            }

            public async Task<IEnumerable<Empleado>> ObtenerTodos()
            {
                return await _context.empleados.Include(a => a.empleados).ToListAsync();
        }

            public async Task<Empleado?> ObtenerPorUid(Guid uid)
            {
                return await _context.empleados.Include(a => a.empleados).FirstOrDefaultAsync(a => a.Uid == uid);
            }

            public async Task Crear(Empleado empleado)
            {
                empleado.Uid = Guid.NewGuid();
                _context.empleados.Add(empleado);
                await _context.SaveChangesAsync();
            }

            public async Task Actualizar(Empleado empleado)
            {
                _context.empleados.Update(empleado);
                await _context.SaveChangesAsync();
                /*
                var autorExiste = await _context.autores.FirstOrDefaultAsync(a => a.Uid == autor.Uid);
                if (autorExiste != null)
                {
                    autorExiste.Nombre = autor.Nombre;
                    autorExiste.Nacionalidad = autor.Nacionalidad;

                    await _context.SaveChangesAsync();
                }*/
            }

            public async Task Listar(Guid uid)
            {
                var empleado = await _context.empleados.FirstOrDefaultAsync(a => a.Uid == uid);
                if (empleado != null)
                {
                    _context.empleados.Remove(empleado);
                    await _context.SaveChangesAsync();
                }
            }
        
    }
}
