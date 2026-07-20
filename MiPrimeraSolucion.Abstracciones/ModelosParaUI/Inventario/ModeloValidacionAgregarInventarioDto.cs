using MiPrimeraSolucion.Abstracciones.ModelosParaUI.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario
{
	public class ModeloValidacionAgregarInventarioDto : ModeloDeValidacionDto
	{
		public int Id { get; set; }
		public int cantidadDeDatosAgregados { get; set; }
	}
}
