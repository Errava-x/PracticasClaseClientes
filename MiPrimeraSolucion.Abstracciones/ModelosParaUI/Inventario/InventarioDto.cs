using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario
{
	public class InventarioDto
	{
		public int id { get; set; }
		[Required(ErrorMessage = "El código del repuesto es obligatorio")]
		[Display(Name = "Código del repuesto")]
		[MinLength(6)]
		public string codigoDelRepuesto { get; set; }
		[Display(Name = "Nombre del repuesto")]
		[Required(ErrorMessage = "El nombre del repuesto es obligatorio")]
		public string nombreDelRepuesto { get; set; }
		[Display(Name = "Marca del repuesto")]
		[Required(ErrorMessage = "La marca del repuesto es obligatoria")]
		public string marcaDelRepuesto { get; set; }
		public string vehiculo { get; set; }
		public string modelo { get; set; }
		public int anio { get; set; }
		public int cantidad { get; set; }
		public DateTime fechaDeRegistro { get; set; }
		public DateTime? fechaDeModificacion { get; set; }
		public bool estado { get; set; }
	}
}


