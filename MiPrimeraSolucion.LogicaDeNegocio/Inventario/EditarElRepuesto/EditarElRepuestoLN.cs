using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.General.Fechas;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.AccesoADatos.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.LogicaDeNegocio.General.Fechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.LogicaDeNegocio.Inventario.EditarElRepuesto
{
	public class EditarElRepuestoLN: IEditarElRepuestoLN
	{
		private readonly IEditarElRepuestoAD _elEditarElRepuestoAD;
		private readonly IFecha _fechas;
		public EditarElRepuestoLN()
		{
			_elEditarElRepuestoAD = new EditarElRepuestoAD();
			_fechas = new Fechas();
		}

		public int Editar(InventarioDto elInventarioParaActualizar)
		{
			DateTime fechaModificacion = _fechas.ObtenerFechaActual();
			int cantidadDeRegistrosAfectados = _elEditarElRepuestoAD.EditarElRepuesto(elInventarioParaActualizar);
			return cantidadDeRegistrosAfectados;
		}
	}
}
