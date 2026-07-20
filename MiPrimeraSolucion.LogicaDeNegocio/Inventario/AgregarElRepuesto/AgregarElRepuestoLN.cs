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

		public ModeloValidacionAgregarInventarioDto Agregar(InventarioDto elInventarioParaGuardar)
		{
			try { 
			// Aquí iría la lógica para agregar el repuesto al inventario, como validaciones y acceso a datos.
			elInventarioParaGuardar.fechaDeRegistro = _fechas.ObtenerFechaActual();
			elInventarioParaGuardar.estado = ObtenerElEstado();
			elInventarioParaGuardar.fechaDeModificacion = null;
			int cantidadDeDatosAfectados = _agregarElRepuestoDA.Agregar(elInventarioParaGuardar);
				//throw new Exception("Error al agregar el repuesto.");
			return new ModeloValidacionAgregarInventarioDto
			{
				esValido = true,
				mensajeDeValidacion = "El repuesto se ha agregado correctamente.",
				Id = elInventarioParaGuardar.id,
				cantidadDeDatosAgregados = cantidadDeDatosAfectados
			};
			} catch (Exception ex)
			{
				//interfaz de manejo de error en base de datos
				//guardarEnBaseDatos.Error(ex);
				Console.WriteLine(ex.ToString());
				// guardar en el visor de eventos de Windows
				return new ModeloValidacionAgregarInventarioDto
				{
					esValido = false,
					mensajeDeValidacion = "Error al agregar el repuesto: " + ex.Message,
					Id = 0,
					cantidadDeDatosAgregados = 0
				};
			}
		}
		private bool ObtenerElEstado()
		{
			return true;
		}
	}
}
