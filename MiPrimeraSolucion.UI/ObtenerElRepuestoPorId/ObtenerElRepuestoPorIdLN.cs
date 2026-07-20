using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.ObtenerRepuestoPorId;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.ObtenerElRepuestoPorId;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.AccesoADatos.Inventario.ObtenerRepuestoPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.ObtenerElRepuestoPorId
{
	public class ObtenerElRepuestoPorIdLN : IObtenerElRepuestoPorIdLN
	{
		private readonly IObtenerRepuestoPorIdAD _obtenerRepuestoPorID;

		public ObtenerElRepuestoPorIdLN()
		{
			_obtenerRepuestoPorID = new ObtenerRepuestoPorIdAD();	
		}

		public InventarioDto Obtener(int id)
		{
			return _obtenerRepuestoPorID.Obtener(id);
		}
	}
}
