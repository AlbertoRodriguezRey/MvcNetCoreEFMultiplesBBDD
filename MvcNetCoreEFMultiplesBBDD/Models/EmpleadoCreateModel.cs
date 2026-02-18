using System.ComponentModel.DataAnnotations;

namespace MvcNetCoreEFMultiplesBBDD.Models
{
    public class EmpleadoCreateModel
    {
        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; }
        
        [Required(ErrorMessage = "El oficio es obligatorio")]
        public string Oficio { get; set; }
        
        [Required(ErrorMessage = "El salario es obligatorio")]
        public int Salario { get; set; }
        
        [Required(ErrorMessage = "El departamento es obligatorio")]
        public string Departamento { get; set; }
    }
}
