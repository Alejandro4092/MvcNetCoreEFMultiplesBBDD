using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosOracle : IRepositoryEmpleados
    {
        private HospitalContext context;
        public RepositoryEmpleadosOracle(HospitalContext context)
        {
            this.context = context;
        }
        public async Task<VistaEmpleado> GetDetallesEmpleadosAsync(int id)
        {
            var consulta = from datos in this.context.VistaEmpleados
                           where datos.Id == id
                           select datos;
            return await consulta.FirstOrDefaultAsync();
           
        }

        public async Task<List<VistaEmpleado>> GetVistaEmpleadosAsync()
        {
            string sql = "begin ";
            sql += "SP_ALL_VEMPLEADOS (:p_cursor_empleados); ";
            sql += " end;";
            OracleParameter pamCursor = new OracleParameter();
            pamCursor.ParameterName = "p_cursor_empleados";
            pamCursor.Value = null;
            pamCursor.Direction = ParameterDirection.Output;
            //INDICAMOS EL TIPO DE ORACLE
            pamCursor.OracleDbType = OracleDbType.RefCursor;
            var consulta = this.context.VistaEmpleados.FromSqlRaw(sql,pamCursor);
            return await consulta.ToListAsync();
        }

        public async Task InsertEmpleadoAsync(string apellido, string oficio, int direc, int salario, int comision, string nombreDept)
        {
            string sql = "begin ";
            sql += "SP_INSERT_EMPLEADO (:p_apellido,:p_oficio,:p_dir,:p_salario,:p_comision,:p_nombredep); ";
            sql += " end;";
            OracleParameter pamApe = new OracleParameter();
            pamApe.ParameterName = "p_apellido";
            pamApe.Value = apellido;
            OracleParameter pamOfi = new OracleParameter();
            pamOfi.ParameterName = "p_oficio";
            pamOfi.Value = oficio;
            OracleParameter pamDirec = new OracleParameter();
            pamDirec.ParameterName = "p_dir";
            pamDirec.Value = direc;
            OracleParameter pamSal = new OracleParameter();
            pamSal.ParameterName = "p_salario";
            pamSal.Value = salario;
            OracleParameter pamComi = new OracleParameter();
            pamComi.ParameterName = "p_comision";
            pamComi.Value = comision;
            OracleParameter pamNomDept = new OracleParameter();
            pamNomDept.ParameterName = "p_nombredep";
            pamNomDept.Value = nombreDept;
            await this.context.Database.ExecuteSqlRawAsync(sql, pamApe, pamOfi, pamDirec, pamSal, pamComi, pamNomDept);
        }
    }
}
