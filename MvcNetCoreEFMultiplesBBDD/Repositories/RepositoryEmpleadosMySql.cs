using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;

#region STORED PROCEDURES AND VIEWS
/*
 create view V_EMPLEADOS
as
    select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO
    , EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC 
    from EMP
    inner join DEPT
    on EMP.DEPT_NO = DEPT.DEPT_NO;
DELIMITER $$
create procedure SP_ALL_EMPLEADOS()
begin
    select * from V_EMPLEADOS;
end $$
DELIMITER ;
DELIMITER $$
create procedure SP_INSERT_EMPLEADO(
    in p_apellido varchar(50),
    in p_oficio varchar(50),
    in p_salario int,
    in p_departamento varchar(50),
    out p_idempleado int
)
begin
    declare v_iddepartamento int;
    declare v_idempleado int;
    select DEPT_NO into v_iddepartamento from DEPT where DNOMBRE = p_departamento;
    select ifnull(max(EMP_NO), 0) + 1 into v_idempleado from EMP;
    insert into EMP (EMP_NO, APELLIDO, OFICIO, SALARIO, FECHA_ALT, DEPT_NO)
    values (v_idempleado, p_apellido, p_oficio, p_salario, curdate(), v_iddepartamento);
    set p_idempleado = v_idempleado;
end $$
DELIMITER ;
 */
#endregion

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosMySql : IRepositoryEmpleados
    {

        private MySqlContext context;

        public RepositoryEmpleadosMySql(MySqlContext context)
        {
            this.context = context;
        }
        public async Task<List<EmpleadoView>> GetEmpleadosVistaAsync()
        {
            string sql = "call SP_ALL_EMPLEADOS()";
            var consulta = this.context.EmpleadosView
                .FromSqlRaw(sql);
            return await consulta.ToListAsync();
            //var consulta = from datos in this.context.EmpleadosView 
            //               select datos;
            //return await consulta.ToListAsync();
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

                command.Parameters.Add(new MySqlParameter("p_apellido", apellido));
                command.Parameters.Add(new MySqlParameter("p_oficio", oficio));
                command.Parameters.Add(new MySqlParameter("p_salario", salario));
                command.Parameters.Add(new MySqlParameter("p_departamento", departamento));

                var paramId = new MySqlParameter("p_idempleado", MySqlDbType.Int32);
                paramId.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramId);

                await command.ExecuteNonQueryAsync();

                return Convert.ToInt32(paramId.Value);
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
