using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

#region STORED PROCEDURES AND VIEWS

//ORACLE
/*
create or replace view V_EMPLEADOS
as
    select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO
    , EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC 
    from EMP
    inner join DEPT
    on EMP.DEPT_NO = DEPT.DEPT_NO;
create or replace procedure SP_ALL_VEMPLEADOS
(p_cursor_empleados out SYS_REFCURSOR)
as
begin
    open p_cursor_empleados for
    select * from V_EMPLEADOS;
end;
create or replace procedure SP_INSERT_EMPLEADO
(
    p_apellido in EMP.APELLIDO%type,
    p_oficio in EMP.OFICIO%type,
    p_salario in EMP.SALARIO%type,
    p_departamento in DEPT.DNOMBRE%type,
    p_idempleado out EMP.EMP_NO%type
)
as
    v_iddepartamento DEPT.DEPT_NO%type;
    v_idempleado EMP.EMP_NO%type;
begin
    select DEPT_NO into v_iddepartamento from DEPT where DNOMBRE = p_departamento;
    select NVL(MAX(EMP_NO), 0) + 1 into v_idempleado from EMP;
    insert into EMP (EMP_NO, APELLIDO, OFICIO, SALARIO, FECHA_ALT, DEPT_NO)
    values (v_idempleado, p_apellido, p_oficio, p_salario, SYSDATE, v_iddepartamento);
    p_idempleado := v_idempleado;
end;
*/


#endregion

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosOracle : IRepositoryEmpleados
    {
        private OracleContext context;

        public RepositoryEmpleadosOracle(OracleContext context)
        {
            this.context = context;
        }

        public async Task<List<EmpleadoView>> GetEmpleadosVistaAsync()
        {
            //begin
            //    sp_procedure(:param1, :param2);
            //end;
            string sql = "begin ";
            sql += " SP_ALL_VEMPLEADOS (:p_cursor_empleados); ";
            sql += " end;";
            OracleParameter pamCursor = new OracleParameter();
            pamCursor.ParameterName = "p_cursor_empleados";
            pamCursor.Value = null;
            pamCursor.Direction = ParameterDirection.Output;
            //INDICAMOS EL TIPO DE ORACLE
            pamCursor.OracleDbType = OracleDbType.RefCursor;
            var consulta = this.context.EmpleadosView
                .FromSqlRaw(sql, pamCursor);
            return await consulta.ToListAsync();
        }

        public async Task<EmpleadoView> GetDetallesEmpleadoAsync(int id)
        {
            var consulta = from datos in this.context.EmpleadosView
                           where datos.IdEmpleado == id
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<int> InsertEmpleadoAsync(string apellido, string oficio, int salario, string departamento)
        {
            var connection = this.context.Database.GetDbConnection();
            await connection.OpenAsync();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SP_INSERT_EMPLEADO";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new OracleParameter("p_apellido", apellido));
                command.Parameters.Add(new OracleParameter("p_oficio", oficio));
                command.Parameters.Add(new OracleParameter("p_salario", salario));
                command.Parameters.Add(new OracleParameter("p_departamento", departamento));

                var paramId = new OracleParameter("p_idempleado", OracleDbType.Int32);
                paramId.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramId);

                await command.ExecuteNonQueryAsync();

                return Convert.ToInt32(paramId.Value.ToString());
            }
        }

        public async Task<List<Departamento>> GetDepartamentosAsync()
        {
            var consulta = from datos in this.context.Departamentos
                           orderby datos.Nombre
                           select datos;
            return await consulta.ToListAsync();
        }
    }
}
