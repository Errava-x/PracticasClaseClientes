using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.ObtenerElRepuestoPorId
{
	public interface IObtenerElRepuestoPorIdLN
	{
		InventarioDto Obtener(int id);
	}
}
