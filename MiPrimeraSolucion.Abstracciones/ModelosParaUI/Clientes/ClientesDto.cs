using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.ModelosParaUI.Clientes
{
    public class ClientesDto
    {
        public int id { get; set; }
        [Required]
        [Display(Name = "Identificación")]
        public int identificacion { get; set; }        
        [Display(Name = "Nombre")]
        public string nombre { get; set; }        
        [Display(Name = "Primero Apellido")]
        public string primerApellido { get; set; }        
        [Display(Name = "Segundo Apellido")]
        public string segundoApellido { get; set; }        
        [Display(Name = "Telefono")]
        public string telefono { get; set; }        
        [Display(Name = "Correo")]
        public string correo { get; set; }
        [Display(Name = "Fecha de Registro")]
        public DateTime fechaDeRegistro { get; set; }
        [Display(Name = "Fecha de Modificación")]
        public DateTime? fechaDeModificacion { get; set; }
        [Display(Name = "Estado")]
        public bool estado { get; set; }
    }
}
