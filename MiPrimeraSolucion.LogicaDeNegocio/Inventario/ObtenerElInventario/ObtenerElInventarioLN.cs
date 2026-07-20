using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.ObtenerElInventario;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.ObtenerElInventario;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.AccesoADatos.Inventario.ObtenerElInventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.ObtenerElInventario
{
	public class ObtenerElInventarioLN: IObtenerElInventarioLN
	{

		private readonly IObtenerElInventarioAD _obtenerElInventarioAD;
		string nombre = "ObtenerElInventarioLN";
		public ObtenerElInventarioLN()
		{
			_obtenerElInventarioAD = new ObtenerElInventarioAD();
		}

		public List<InventarioDto> Obtener()
		{
			Log("Obteniendo el inventario...");
			List<InventarioDto> inventario = _obtenerElInventarioAD.ObtenerElInventario();
			return inventario;
		}

		private void Log(string mensaje)
		{
			Console.WriteLine($"[{nombre}] {mensaje}");
		}
	}
}
