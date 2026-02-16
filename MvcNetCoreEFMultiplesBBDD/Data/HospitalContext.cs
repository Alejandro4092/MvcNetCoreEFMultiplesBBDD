using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Models;
using System.Numerics;

namespace MvcNetCoreEFMultiplesBBDD.Data
{
    public class HospitalContext:DbContext
    {
        public HospitalContext()
        { }
        public HospitalContext(DbContextOptions<HospitalContext> options) : base(options) { }

        public DbSet<VistaEmpleado> VistaEmpleados { get; set; }

    }
}