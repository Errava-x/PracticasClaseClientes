using MiPrimeraSolucion.Abstracciones.AccesoADatos.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.Abstracciones.LogicaDeNegocio.Inventario.EditarElRepuesto;
using MiPrimeraSolucion.Abstracciones.ModelosParaUI.Inventario;
using MiPrimeraSolucion.AccesoADatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrimeraSolucion.AccesoADatos.Inventario.EditarElRepuesto
{
	public class EditarElRepuestoAD: IEditarElRepuestoAD
	{
		private readonly Contexto elContexto;

		public EditarElRepuestoAD()
		{
			elContexto = new Contexto();
		}
		public int EditarElRepuesto(InventarioDto elRepuestoParaActualizar)
		{
			InventarioEntidad elRepuestoAEditar = elContexto.Inventarios.Where(repuestoEnBaseDeDatos => repuestoEnBaseDeDatos.id == elRepuestoParaActualizar.id).FirstOrDefault();
			if (elRepuestoAEditar != null)
			{
				elRepuestoAEditar.cantidad = elRepuestoParaActualizar.cantidad;
				elRepuestoAEditar.estado = elRepuestoParaActualizar.estado;
				elRepuestoAEditar.codigoDelRepuesto = elRepuestoParaActualizar.codigoDelRepuesto;
				elRepuestoAEditar.fechaDeModificacion = elRepuestoParaActualizar.fechaDeModificacion;
				int cantidadDeDatosActualizados = elContexto.SaveChanges();
				return cantidadDeDatosActualizados;
			}
			return 0;
		}
	}
}
