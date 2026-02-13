using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    #region
    //--Sqlserver
    //    create view V_EMPLEADOS
    //as
    //select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC FROM EMP INNER JOIN DEPT ON EMP.DEPT_NO= DEPT.DEPT_NO
    //go
    //SELECT * FROM V_EMPLEADOS
    //--Oracle
//    CREATE or replace VIEW V_EMPLEADOS AS
//SELECT EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC
//FROM EMP
//INNER JOIN DEPT ON EMP.DEPT_NO = DEPT.DEPT_NO;
//    SELECT* FROM V_EMPLEADOS;  
    #endregion
    public class RepositoryEmpleado
    {
        private HospitalContext context;
        public RepositoryEmpleado(HospitalContext context)
        {
            this.context = context;
        }
        public async Task<List<VistaEmpleado>> GetVistaEmpleadosAsync()
        {
            var consulta = from datos in this.context.VistaEmpleados select datos;
            return await consulta.ToListAsync();
        }
        public async Task<VistaEmpleado> FindEnfermoAsync(int id)
        {
            var consulta = from datos in this.context.VistaEmpleados
                            where datos.Id == id
                            select datos;
            return await consulta.FirstOrDefaultAsync();
        }

    }
   }

