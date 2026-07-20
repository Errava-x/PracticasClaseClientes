using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.General.Fechas;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.AccesoADatos.Inventario.AgregarElRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.AgregarElRepuesto
{
	public class AgregarElRepuestoLN : IAgregarElRepuestoLN
	{
		private readonly IAgregarElRepuestoAD _agregarElRepuestoDA;
		private readonly IFecha _fechas;
		public AgregarElRepuestoLN()
		{
			_agregarElRepuestoDA = new AgregarElRepuestoAD();
			_fechas = new Fechas();
		}

		public int Agregar(InventarioDto elInventarioParaGuardar)
		{
			// Aquí iría la lógica para agregar el repuesto al inventario, como validaciones y acceso a datos.
			elInventarioParaGuardar.fechaDeRegistro = _fechas.ObtenerFechaActual();
			elInventarioParaGuardar.estado = ObtenerElEstado();
			elInventarioParaGuardar.fechaDeModificacion = null;
			int cantidadDeDatosAfectados = _agregarElRepuestoDA.Agregar(elInventarioParaGuardar);
			return cantidadDeDatosAfectados;
		}
		private bool ObtenerElEstado()
		{
			return true;
		}
	}
}
