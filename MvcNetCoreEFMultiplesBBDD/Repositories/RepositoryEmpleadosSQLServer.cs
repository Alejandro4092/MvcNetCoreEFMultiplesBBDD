using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using Org.BouncyCastle.Pqc.Crypto.Lms;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    
    public class RepositoryEmpleadosSQLServer:IRepositoryEmpleados
    {
        private HospitalContext context;
        public RepositoryEmpleadosSQLServer(HospitalContext context)
        {
            this.context = context;
        }
        public async Task<List<VistaEmpleado>> GetVistaEmpleadosAsync()
        {
            string sql = "SP_ALL_VEMPLEADOS";
            var consulta = this.context.VistaEmpleados.FromSqlRaw(sql);
            List<VistaEmpleado> data = await consulta.ToListAsync();
            return data;
        }
        public async Task<VistaEmpleado> GetDetallesEmpleadosAsync(int id)
        {
            var consulta = from datos in this.context.VistaEmpleados
                            where datos.Id == id
                            select datos;
            return await consulta.FirstOrDefaultAsync();
        }
        public async Task InsertEmpleadoAsync(string apellido, string oficio, int direc, int salario, int comision, string nombreDept)
        {
            string sql = "SP_INSERT_EMPLEADO @apellido, @oficio, @dir, @salario, @comision, @nombreDep";
            SqlParameter pamApe = new SqlParameter("@apellido", apellido);
            SqlParameter pamOfi = new SqlParameter("@oficio", oficio);
            SqlParameter pamDirec = new SqlParameter("@dir", direc);
            SqlParameter pamSal = new SqlParameter("@salario", salario);
            SqlParameter pamComi = new SqlParameter("@comision", comision);
            SqlParameter pamNomDept = new SqlParameter("@nombreDep", nombreDept);
            await this.context.Database.ExecuteSqlRawAsync(sql, pamApe, pamOfi, pamDirec, pamSal, pamComi, pamNomDept);
        }
    }
}

