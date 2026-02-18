using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using System.Diagnostics.Metrics;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    #region PROCEDURES AND VIEWS
    //    create or alter view V_EMPLEADOS
    //as
    //	select EMP.EMP_NO as IDEMPLEADO,
    //        EMP.APELLIDO,
    //        EMP.OFICIO,
    //        EMP.SALARIO,
    //        dept.DEPT_NO AS IDDEPARTAMENTO,
    //        DEPT.DNOMBRE,
    //        DEPT.LOC as LOCALIDAD
    //    from EMP
    //    inner join DEPT on DEPT.DEPT_NO = EMP.DEPT_NO
    //go
    // -- ORACLE
    //    create or replace view V_EMPLEADOS
    //as
    //    select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO,
    //    EMP.SALARIO, DEPT.DNOMBRE, DEPT.LOC
    //    from EMP
    //    inner join DEPT
    //    on EMP.DEPT_NO = DEPT.DEPT_NO
    #endregion
    public class RepositoryEmpleados
    {
        private EmpleadosContext context;

        public RepositoryEmpleados(EmpleadosContext context)
        {
            this.context = context;
        }

        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            var consulta = from datos in this.context.Empleados
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Empleado> FindEmpleadoAsync(int idempleado)
        {
            var consulta = from datos in this.context.Empleados
                           where datos.IdEmpleado == idempleado
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }
    }
}
