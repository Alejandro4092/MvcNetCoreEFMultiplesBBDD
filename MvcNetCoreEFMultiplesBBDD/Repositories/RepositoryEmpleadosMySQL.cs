using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using MySql.Data.MySqlClient;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosMySQL : IRepositoryEmpleados
    {
        private HospitalContext context;
        public RepositoryEmpleadosMySQL(HospitalContext context)
        {
            this.context = context;
        }
        public async Task<VistaEmpleado> GetDetallesEmpleadosAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<VistaEmpleado>> GetVistaEmpleadosAsync()
        {
            string sql = "CALL SP_ALL_VEMPLEADOS()";
            var consulta = this.context.VistaEmpleados.FromSqlRaw(sql);
            List<VistaEmpleado> data = await consulta.ToListAsync();
            return data;
        }

        public async Task InsertEmpleadoAsync(string apellido, string oficio, int direc, int salario, int comision, string nombreDept)
        {
            using var transaction = await this.context.Database.BeginTransactionAsync();
            try
            {
                string sql = "CALL SP_INSERT_EMPLEADO(@apellido, @oficio, @dir, @salario, @comision, @nombreDep)";
                MySqlParameter pamApe = new MySqlParameter("@apellido", apellido);
                MySqlParameter pamOfi = new MySqlParameter("@oficio", oficio);
                MySqlParameter pamDirec = new MySqlParameter("@dir", direc);
                MySqlParameter pamSal = new MySqlParameter("@salario", salario);
                MySqlParameter pamComi = new MySqlParameter("@comision", comision);
                MySqlParameter pamNomDept = new MySqlParameter("@nombreDep", nombreDept);
                
                await this.context.Database.ExecuteSqlRawAsync(sql, pamApe, pamOfi, pamDirec, pamSal, pamComi, pamNomDept);
                await transaction.CommitAsync();
                
                // Limpia el change tracker
                this.context.ChangeTracker.Clear();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
