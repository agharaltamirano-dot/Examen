using Domai.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Infraestructure.Data.BdContext;

namespace Infraestructure.Data
{
    public class BdContext :DbContext
    {
            public BdContext(DbContextOptions<BdContext> options) : base(options) { }
            public DbSet<Empleado> empleados { get; set; }
        }
}
