using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domai.Entities
{
    public class Empleado
    {
        public object empleados;

        [Key]
            public Guid Uid { get; set; }
            public string? Nombre { get; set; }
            public string? Cargo { get; set; }
            public string? Estado { get; set; }
           
        
    }
}
