using MiPrimeraSolucion.Abstracciones.ModelosParaUI.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario
{
	public class ValidacionObtenerInventarioDto : ModeloDeValidacionDto
	{
		public List<InventarioDto> inventarios { get; set; }
	}
}
