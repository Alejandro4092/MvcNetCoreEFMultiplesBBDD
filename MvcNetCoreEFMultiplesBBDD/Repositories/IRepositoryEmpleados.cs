using Humanizer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Models;
using Mysqlx.Crud;
using Org.BouncyCastle.Utilities.Zlib;
using System.Collections.Generic;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    #region Procedures
    //--Sqlserver
    //    create view V_EMPLEADOS
    //as
    //select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC FROM EMP INNER JOIN DEPT ON EMP.DEPT_NO= DEPT.DEPT_NO
    //go
    //    SELECT* FROM V_EMPLEADOS;  
    //    create procedure SP_ALL_VEMPLEADOS
    //as
    //select* from V_EMPLEADOS
    //go
    //    create PROCEDURE SP_INSERT_EMPLEADO(@apellido NVARCHAR(50),@oficio NVARCHAR(50),@dir INT, @salario INT,@comision INT, @nombreDep NVARCHAR(50))
    //AS
    //BEGIN
    //    SET NOCOUNT ON;
    //    DECLARE @IdDept INT;
    //    DECLARE @NuevoEmpNo INT;
    //    SELECT @IdDept = DEPT_NO
    //    FROM DEPT
    //    WHERE DNOMBRE = @NombreDep;
    //    SELECT @NuevoEmpNo = MAX(EMP_NO) + 1 FROM EMP;
    //    INSERT INTO EMP
    //    (EMP_NO, APELLIDO, OFICIO, DIR, FECHA_ALT, SALARIO, COMISION, DEPT_NO)
    //    VALUES
    //    (@NuevoEmpNo, @apellido, @oficio, @dir, GETDATE(), @salario, @comision, @IdDept);
    //    END;
    //GO

    //--Oracle
    //    CREATE or replace VIEW V_EMPLEADOS AS
    //SELECT EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC
    //FROM EMP
    //INNER JOIN DEPT ON EMP.DEPT_NO = DEPT.DEPT_NO;

    //    create or REPLACE procedure SP_ALL_VEMPLEADOS(p_cursor_empleados out SYS_REFCURSOR)
    //as
    //BEGIN
    //OPEN p_cursor_empleados FOR SELECT* FROM V_EMPLEADOS;
    //END;
    //    CREATE OR REPLACE PROCEDURE SP_INSERT_EMPLEADO(
    //    p_apellido NVARCHAR2,
    //    p_oficio NVARCHAR2,
    //    p_dir NUMBER,
    //    p_salario NUMBER,
    //    p_comision NUMBER,
    //    p_nombredep NVARCHAR2)
    //AS
    //    v_iddept      NUMBER;
    //    v_nuevoempno NUMBER;
    //    BEGIN
    //        SELECT DEPT_NO
    //        INTO v_iddept
    //        FROM DEPT
    //        WHERE DNOMBRE = p_nombredep;
    //    SELECT NVL(MAX(EMP_NO),0) + 1
    //    INTO v_nuevoempno
    //    FROM EMP;
    //    INSERT INTO EMP
    //    (EMP_NO, APELLIDO, OFICIO, DIR, FECHA_ALT, SALARIO, COMISION, DEPT_NO)
    //    VALUES
    //    (v_nuevoempno, p_apellido, p_oficio, p_dir, SYSDATE, p_salario, p_comision, v_iddept);
    //    END;
    //MYSQL
    //    create view V_EMPLEADOS
    //as
    //select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO, EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC FROM EMP INNER JOIN DEPT ON EMP.DEPT_NO= DEPT.DEPT_NO
    //DELIMITER $$

    //CREATE PROCEDURE SP_ALL_VEMPLEADOS()
    //BEGIN
    //    SELECT* FROM V_EMPLEADOS;
    //END $$

    //DELIMITER ;
//    DELIMITER //

//CREATE PROCEDURE SP_INSERT_EMPLEADO(
//    IN p_apellido VARCHAR(50),
//    IN p_oficio VARCHAR(50),
//    IN p_dir INT,
//    IN p_salario INT,
//    IN p_comision INT,
//    IN p_nombredep VARCHAR(50)
//)
//BEGIN
//    DECLARE v_iddept INT;
//    DECLARE v_nuevoempno INT;
//    SELECT DEPT_NO
//    INTO v_iddept
//    FROM DEPT
//    WHERE DNOMBRE = p_nombredep;
//    SELECT IFNULL(MAX(EMP_NO),0) + 1
//    INTO v_nuevoempno
//    FROM EMP;
//    INSERT INTO EMP
//    (EMP_NO, APELLIDO, OFICIO, DIR, FECHA_ALT, SALARIO, COMISION, DEPT_NO)
//    VALUES
//    (v_nuevoempno, p_apellido, p_oficio, p_dir, NOW(), p_salario, p_comision, v_iddept);
//    COMMIT;
//END //

//DELIMITER;
    #endregion
    public interface IRepositoryEmpleados
    {
        Task<List<VistaEmpleado>> GetVistaEmpleadosAsync();
        Task<VistaEmpleado> GetDetallesEmpleadosAsync(int id);
        Task InsertEmpleadoAsync(string apellido, string oficio, int direc, int salario, int comision, string nombreDept);
    }
}
