using Humanizer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using System;
using System.Data;
using System.Diagnostics.Metrics;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosSQLServer:IRepositoryEmpleados
    {
        #region STORED PROCEDURES AND VIEWS
        /*
        SQL Server
        ALTER VIEW V_EMPLEADOS
        AS
        SELECT CAST(ISNULL(ROW_NUMBER() OVER (ORDER BY E.EMP_NO),0) AS INT)  AS IDEMPLEADO,
                E.APELLIDO, E.OFICIO, E.SALARIO, E.DEPT_NO, D.DNOMBRE AS DEPARTAMENTO, D.LOC AS LOCALIDAD
        FROM EMP E INNER JOIN DEPT D ON E.DEPT_NO = D.DEPT_NO
        GO
        create procedure SP_ALL_VEMPLEADOS
        as
	        select * from V_EMPLEADOS
        GO
        create procedure SP_INSERT_EMPLEADO
            @APELLIDO NVARCHAR(50),
            @OFICIO NVARCHAR(50),
            @SALARIO INT,
            @DEPARTAMENTO NVARCHAR(50),
            @IDEMPLEADO INT OUTPUT
        as
        begin
            declare @IDDEPARTAMENTO INT;
            select @IDDEPARTAMENTO = DEPT_NO from DEPT where DNOMBRE = @DEPARTAMENTO;
            select @IDEMPLEADO = ISNULL(MAX(EMP_NO), 0) + 1 from EMP;
            insert into EMP (EMP_NO, APELLIDO, OFICIO, SALARIO, FECHA_ALT, DEPT_NO)
            values (@IDEMPLEADO, @APELLIDO, @OFICIO, @SALARIO, GETDATE(), @IDDEPARTAMENTO);
        end
        GO
        */

        #endregion

        private SqlServerContext context;

        public RepositoryEmpleadosSQLServer(SqlServerContext context)
        {
            this.context = context;
        }

        public async Task <List<EmpleadoView>> GetEmpleadosVistaAsync()
        {
            string sql = "SP_ALL_VEMPLEADOS";
            var consulta = this.context.EmpleadosView
                .FromSqlRaw(sql);
            List<EmpleadoView> data = await
                consulta.ToListAsync();
            return data;
            //var consulta = from datos in this.context.EmpleadosView select datos;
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

                command.Parameters.Add(new SqlParameter("@APELLIDO", apellido));
                command.Parameters.Add(new SqlParameter("@OFICIO", oficio));
                command.Parameters.Add(new SqlParameter("@SALARIO", salario));
                command.Parameters.Add(new SqlParameter("@DEPARTAMENTO", departamento));

                var paramId = new SqlParameter("@IDEMPLEADO", SqlDbType.Int);
                paramId.Direction = ParameterDirection.Output;
                command.Parameters.Add(paramId);

                await command.ExecuteNonQueryAsync();

                return (int)paramId.Value;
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
