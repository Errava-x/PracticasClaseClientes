using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Entidades
{
	[Table("INVENTARIO")]
	public class InventarioEntidad
	{
		[Column("ID")]
		[Key]
		public int id { get; set; }
		[Column("CODIGO_REPUESTO")]
		public string codigoDelRepuesto { get; set; }
		[Column("NOMBRE_REPUESTO")]
		public string nombreDelRepuesto { get; set; }
		[Column("MARCA_REPUESTO")]
		public string marcaDelRepuesto { get; set; }
		[Column("VEHICULO")]
		public string vehiculo { get; set; }
		[Column("MODELO")]
		public string modelo { get; set; }
		[Column("ANIO")]
		public int anio { get; set; }
		[Column("CANTIDAD")]
		public int cantidad { get; set; }
		[Column("FECHA_REGISTRO")]
		public DateTime fechaDeRegistro { get; set; }
		[Column("FECHA_MODIFICACION")]
		public DateTime? fechaDeModificacion { get; set; }
		[Column("ESTADO")]
		public bool estado { get; set; }
	}
}
